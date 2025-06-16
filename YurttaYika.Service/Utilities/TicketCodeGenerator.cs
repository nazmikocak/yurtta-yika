using System.Security.Cryptography;

namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// Creates the short code under the QR code, which the attendant can type.
    /// </summary>
    public static class TicketCodeGenerator
    {
        public const int Length = 8;

        // Without the characters that look alike: 0 and O, 1, I and L.
        private const string Characters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";


        public static string Generate()
            => RandomNumberGenerator.GetString(Characters, Length);


        /// <summary>
        /// Writes the code in two groups of four.
        /// </summary>
        public static string Format(string code)
            => $"{code[..4]} {code[4..]}";
    }
}
