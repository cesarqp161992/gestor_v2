using Siga.Modules.AccessControl.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace Siga.Modules.AccessControl.Infrastructure.Services;

public class SoapAuthenticationService : IAuthenticationService
{
    public Task DeactivateUserAsync(string userCode, string comment)
    {
        // ****************************************************************************************************
        // DEVELOPER NOTE:
        // This is a placeholder implementation. The WSDL at http://hermes/SOAP-Seguridad2/Autenticacion.asmx
        // was not accessible from the build environment.
        //
        // Please generate the SOAP client using the `dotnet-svcutil` tool in your local environment
        // and replace this placeholder with the actual implementation that calls the `fnc_D_Usuario` method.
        // ****************************************************************************************************

        Console.WriteLine($"[Placeholder] Deactivating user '{userCode}' with comment: '{comment}'.");
        return Task.CompletedTask;
    }
}
