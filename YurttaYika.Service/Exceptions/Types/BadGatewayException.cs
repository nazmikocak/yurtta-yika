namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class BadGatewayException : Exception
    {
        public BadGatewayException(string message, string code) : base(message)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
