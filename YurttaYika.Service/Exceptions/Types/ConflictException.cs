namespace YurttaYika.Service.Exceptions.Types
{
    public sealed class ConflictException : Exception
    {
        public ConflictException(string message, string code) : base(message)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
