namespace Siga.Shared.Kernel.Exceptions;

public abstract class SigaBaseException : Exception
{
    protected SigaBaseException(string message) : base(message)
    {
    }
}
