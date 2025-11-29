namespace Siga.Modules.AccessControl.Application.Interfaces;

public interface IAuthenticationService
{
    Task DeactivateUserAsync(string userCode, string comment);
}
