namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class ForbiddenException : Exception
    {
        public ForbiddenException(string message, string code) : base(message)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
