using QRCoder;

namespace YurttaYika.Infrastructure.Generators
{
    public sealed class QrCodeGenerator : IQrCodeGenerator
    {
        private const int PixelsPerModule = 10;


        /// <inheritdoc />
        public byte[] CreatePng(string content)
        {
            using var data = QRCodeGenerator.GenerateQrCode(content, QRCodeGenerator.ECCLevel.M);
            using var code = new PngByteQRCode(data);

            // The dark color of the palette, #1F2A3A.
            return code.GetGraphic(PixelsPerModule, [0x1F, 0x2A, 0x3A], [0xFF, 0xFF, 0xFF]);
        }
    }
}
