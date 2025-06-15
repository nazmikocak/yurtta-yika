namespace YurttaYika.Infrastructure.Generators
{
    /// <summary>
    /// Draws QR codes for tickets and attendant cards.
    /// </summary>
    public interface IQrCodeGenerator
    {
        /// <summary>
        /// Returns a PNG image of the QR code, with the empty border that scanners need.
        /// </summary>
        byte[] CreatePng(string content);
    }
}
