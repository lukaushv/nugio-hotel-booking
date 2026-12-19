namespace Nugios.Application.Exceptions
{
    /// <summary>
    /// An expected business failure. The message is for logs; clients get a localized text based on the code.
    /// </summary>
    public abstract class BusinessException(string code, string message) : Exception(message)
    {
        public string Code { get; } = code;
    }
}
