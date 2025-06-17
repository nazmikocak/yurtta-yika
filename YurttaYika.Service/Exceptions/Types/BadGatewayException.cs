namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class BadGatewayException : Exception
    {
        public BadGatewayException(string message, string code, Exception? innerException = null) : base(message, innerException)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
