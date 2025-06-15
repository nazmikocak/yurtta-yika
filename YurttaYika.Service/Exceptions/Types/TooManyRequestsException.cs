namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class TooManyRequestsException : Exception
    {
        public TooManyRequestsException(string message, string code) : base(message)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
