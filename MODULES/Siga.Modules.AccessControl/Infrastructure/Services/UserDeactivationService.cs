using Microsoft.EntityFrameworkCore;
using Siga.Modules.AccessControl.Application.Interfaces;
using Siga.Modules.AccessControl.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace Siga.Modules.AccessControl.Infrastructure.Services;

public class UserDeactivationService : IUserDeactivationService
{
    private readonly AccessControlDbContext _context;
    private readonly IAuthenticationService _authenticationService;

    public UserDeactivationService(AccessControlDbContext context, IAuthenticationService authenticationService)
    {
        _context = context;
        _authenticationService = authenticationService;
    }

    public async Task DeactivateUsersAsync()
    {
        var usersToDeactivate = await _context.Users
            .FromSqlRaw(@"
                select ua.* from usuarios ua
                where
                musuestado = 1
                and upper(musuconst) like 'CONSULTOR%'
                and not exists(
                select 1 from(
                select distinct 'Planilla' origen,p.idppicodigo,e.mppidni dni,e.mppiruc ruc,upper(u.musuconst) usuario, trim(trim(e.mppiappater) ||' '|| trim(e.mppiapmater) ||' ' || trim(e.mppinombres)) nombre
                from s_personal p
                inner join entes e on e.idppicodigo = p.idppicodigo
                left join userdescri u on u.idppicodigo = e.idppicodigo
                where p.perestado = 1

                union

                select distinct 'Orden' origen,oc.idppicodigo, nvl(e.mppidni,substr(e.mppiruc,3,8)), e.mppiruc, upper(u.musuconst), trim(trim(e.mppiappater) ||' '|| trim(e.mppiapmater) ||' ' || trim(e.mppinombres)) nombre
                from ordencab oc
                inner join entes e on e.idppicodigo = oc.idppicodigo and e.mppiruc not like '20%'
                left join userdescri u on u.idppicodigo = e.idppicodigo and upper(u.musuconst) like 'CONSULTOR%'
                where oc.octiposelord = 'E'
                and oc.ocatipord = 'S'
                and oc.idedocodigo <> '002'
                and current_date between ocafechaini and ocafechafin + 15

                union

                select distinct 'Contrato' origen,cd.idppicodigo, nvl(e.mppidni,substr(e.mppiruc,3,8)), e.mppiruc, upper(u.musuconst), trim(trim(e.mppiappater) ||' '|| trim(e.mppiapmater) ||' ' || trim(e.mppinombres)) nombre
                from contradet cd
                inner join entes e on e.idppicodigo = cd.idppicodigo and e.mppiruc not like '20%'
                left join userdescri u on u.idppicodigo = e.idppicodigo and upper(u.musuconst) like 'CONSULTOR%'
                where
                idedocodigo not in( '002' ,'240','024','246','242','241')
                and current_date between cdefecini and cdefecfin + 15

                ) tabx
                where
                ua.musuconst = tabx.usuario
                )
                and musuconst not like 'CFAG%'
                and musuconst not in('SIGA_PROINVE')
            ")
            .ToListAsync();

        foreach (var user in usersToDeactivate)
        {
            try
            {
                await _authenticationService.DeactivateUserAsync(user.Musuconst, "Depuración de usuarios");
                user.Musuestado = "0";
                _context.Update(user);
            }
            catch (Exception ex)
            {
                // In a real application, use a proper logger (e.g., Serilog, ILogger)
                Console.WriteLine($"Failed to deactivate user {user.Musuconst}: {ex.Message}");
                // Continue to the next user
            }
        }

        await _context.SaveChangesAsync();
    }
}
