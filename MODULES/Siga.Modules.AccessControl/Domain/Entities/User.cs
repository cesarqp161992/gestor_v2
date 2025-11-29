namespace Siga.Modules.AccessControl.Domain.Entities;

public class User
{
    public required string Musuconst { get; set; }
    public string? Musucodebar { get; set; }
    public string? Mgbcreauser { get; set; }
    public DateTime? Mgbcreadate { get; set; }
    public string? Mgbsysuser { get; set; }
    public DateTime? Mgbsysdate { get; set; }
    public string? Musuestado { get; set; }
    public string? TokenRecovery { get; set; }
}
