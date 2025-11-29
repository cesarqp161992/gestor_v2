# Proyecto GESTOR V2 - Modernización de ERP

Bienvenido al proyecto de modernización del ERP gubernamental "SIGA GESTOR". Este documento sirve como guía central para desarrolladores, arquitectos y miembros del equipo técnico.

## 1. Detalles de la Arquitectura del Proyecto

Este proyecto adopta una arquitectura de **Monolito Modular** con el objetivo de equilibrar la cohesión del dominio, la autonomía del equipo y la simplicidad operativa. La estructura de la solución está diseñada para desacoplar los diferentes contextos de negocio (módulos) mientras se mantiene un único despliegue.

### Estructura de la Solución

La solución se organiza en tres carpetas principales:

-   `SHARED/`: Contiene el núcleo compartido (`Shared.Kernel`). Este proyecto alberga abstracciones, interfaces comunes (ej. `IRepository<T>`), DTOs compartidos, excepciones base y cualquier otro código que deba ser transversal a todos los módulos. **Regla clave:** El Kernel no debe tener dependencias de ningún módulo.

-   `MODULES/`: Es el corazón de la aplicación. Cada subcarpeta representa un **Módulo de Negocio** autocontenido (ej. `AccessControl`).
    -   **Autonomía del Módulo:** Cada módulo gestiona su propio dominio, su propia base de datos (o esquema) y sus propias dependencias.
    -   **Clean Architecture Interna:** Dentro de cada módulo, aplicamos estrictamente **Clean Architecture (Arquitectura Hexagonal)**, organizando el código en las siguientes capas:
        -   `Domain`: Contiene las entidades, agregados y objetos de valor. Es el núcleo puro del negocio, sin dependencias externas.
        -   `Application`: Orquesta los casos de uso (comandos y consultas de CQRS), define interfaces para repositorios y servicios externos, y contiene la lógica de validación.
        -   `Infrastructure`: Implementa las interfaces definidas en la capa de aplicación. Aquí residen el `DbContext` de EF Core, los repositorios, los clientes de servicios externos (SOAP/REST) y la configuración de dependencias.

-   `HOSTS/`: Son los puntos de entrada a la aplicación. Estos proyectos consumen los módulos para exponer su funcionalidad.
    -   `Siga.API`: Una Web API que expone la funcionalidad de los módulos a través de endpoints REST.
    -   `Siga.Worker`: Una aplicación de consola que ejecuta tareas en segundo plano (background jobs) utilizando Hangfire.

### Comunicación entre Módulos

La comunicación entre módulos se realiza de forma asíncrona a través de un **bus de eventos en memoria**. Un módulo publica un evento de integración (ej. `UserCreatedIntegrationEvent`) y otros módulos pueden suscribirse a él para reaccionar. Esto mantiene a los módulos desacoplados y previene el acoplamiento directo a través de llamadas a métodos.

---

## 2. ADR-001: Adopción de Monolito Modular sobre Microservicios

-   **Estado:** Aceptado
-   **Fecha:** 2025-11-29

### Contexto

El equipo está iniciando la modernización del ERP "SIGA GESTOR". Se necesita una arquitectura que soporte el desarrollo paralelo, facilite la mantenibilidad a largo plazo y se alinee con las capacidades y el contexto del equipo actual. Las dos principales candidatas son Microservicios y Monolito Modular.

-   **Equipo:** 4 desarrolladores.
-   **Carga de usuarios:** ~60 usuarios concurrentes.
-   **Complejidad del dominio:** Existen procesos de negocio complejos y transversales que requieren alta consistencia transaccional (ej. gestión de Viáticos).

### Decisión

Se ha decidido adoptar una arquitectura de **Monolito Modular** con comunicación interna gestionada por un **bus de eventos en memoria**.

### Justificación

1.  **Reducción de la Complejidad Operativa:** Una arquitectura de microservicios introduce una sobrecarga significativa en gestión de red, resiliencia (circuit breakers, reintentos), observabilidad distribuida y complejidad de despliegue (orquestación, service discovery). Con un equipo de 4 personas, esta sobrecarga desviaría el foco del desarrollo de funcionalidades de negocio.

2.  **Facilidad en el Despliegue y Pruebas:** Al ser una única unidad de despliegue, el monolito modular simplifica drásticamente el pipeline de CI/CD, las pruebas de integración y la gestión de versiones.

3.  **Consistencia Transaccional:** Los procesos de negocio transversales se benefician de la capacidad de ejecutar operaciones en una única transacción de base de datos, evitando la complejidad de sagas distribuidas y garantizando la consistencia de los datos de forma nativa.

4.  **Evolución Futura:** Esta arquitectura no impide una futura migración a microservicios. Si un módulo crece en complejidad o requiere un escalado independiente, su alta cohesión y bajo acoplamiento facilitarán su extracción como un microservicio individual (siguiendo el patrón Strangler Fig).

---

## 3. Especificaciones Técnicas del Proyecto

-   **Framework:** .NET 8
-   **Arquitectura:** Clean Architecture (Hexagonal) por módulo
-   **Patrones de Diseño:**
    -   CQRS (con `MediatR`)
    -   Repository Pattern & Unit of Work
    -   Dependency Injection (nativo de .NET)
    -   Options Pattern (para configuración)
-   **ORM:** Entity Framework Core 8 (Code-First)
-   **Base de Datos:** Oracle (inicialmente)
-   **Tareas en Segundo Plano:** Hangfire
-   **Validación:** FluentValidation

---

## 4. Estándares y Convenciones para Desarrolladores

1.  **El Módulo es el Rey:** Todo nuevo código de negocio debe pertenecer a un módulo. Si un nuevo concepto no encaja en un módulo existente, se debe discutir la creación de uno nuevo.
2.  **Cero Acoplamiento Directo:** Un módulo **NUNCA** debe referenciar directamente a otro módulo. La comunicación se realiza exclusivamente a través del bus de eventos en memoria.
3.  **Depender de Abstracciones:** La comunicación entre las capas de un módulo (Application e Infrastructure) se basa en interfaces. La infraestructura implementa, la aplicación consume.
4.  **Inyección de Dependencias Explícita:** Utilizar la inyección de constructores para todas las dependencias. Cada módulo debe registrar sus propios servicios a través de su clase de `Extensions`.
5.  **Pruebas Unitarias:** Todo nuevo caso de uso (Handler de MediatR) debe estar cubierto por pruebas unitarias, mockeando las dependencias externas (repositorios, servicios).

---

## 5. Arquitectura de Workers y Tareas en Segundo Plano

El proyecto `Siga.Worker` es el host dedicado a ejecutar lógica de negocio que no necesita ser sincrónica o que debe ejecutarse de forma recurrente.

-   **Framework:** Se utiliza **Hangfire** para la gestión, ejecución y monitorización de tareas.
-   **Tipos de Tareas:**
    -   **Fire-and-Forget:** Tareas que se ejecutan una vez y no se necesita esperar su resultado (ej. enviar una notificación por correo).
    -   **Delayed:** Tareas que se programan para ejecutarse después de un tiempo determinado.
    -   **Recurring:** Tareas que se ejecutan en un intervalo regular (ej. `Cron.Daily()`). El `UserDeactivationJob` es un ejemplo de esto.

### Implementación

1.  **Definir la Lógica:** La lógica de la tarea se implementa en un servicio dentro de la capa de Infraestructura del módulo correspondiente (ej. `UserDeactivationService`).
2.  **Registrar el Job:** En el `Program.cs` del `Siga.Worker`, se utiliza el `RecurringJobManager` de Hangfire para programar la ejecución del servicio.
3.  **Inyección de Dependencias:** El contenedor de DI de .NET se encarga de instanciar el servicio y sus dependencias cuando Hangfire ejecuta la tarea, asegurando que toda la lógica de negocio se resuelva correctamente.
