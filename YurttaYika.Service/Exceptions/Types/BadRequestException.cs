namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class BadRequestException : Exception
    {
        public BadRequestException(string message, string code) : base(message)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
