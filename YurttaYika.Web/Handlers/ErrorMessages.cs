namespace YurttaYika.Web.Handlers;

/// <summary>
/// The texts shown when only the HTTP status code of a failure is known.
/// </summary>
public static class ErrorMessages
{
    public const string Validation = "Lütfen işaretli alanları kontrol edin.";


    public static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status401Unauthorized => "Giriş Yapmanız Gerekiyor",
            StatusCodes.Status403Forbidden => "Bu Sayfaya Erişemezsiniz",
            StatusCodes.Status404NotFound => "Sayfa Bulunamadı",
            StatusCodes.Status429TooManyRequests => "Çok Fazla Deneme Yapıldı",
            >= 500 => "Beklenmeyen Bir Sorun Oluştu",
            _ => "İşlem Tamamlanamadı"
        };
    }


    public static string GetMessage(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status401Unauthorized => "Devam etmek için giriş yapın.",
            StatusCodes.Status403Forbidden => "Bu işlem için yetkiniz bulunmuyor.",
            StatusCodes.Status404NotFound => "Aradığınız sayfa kaldırılmış veya adresi değişmiş olabilir.",
            StatusCodes.Status429TooManyRequests => "Lütfen biraz bekleyip yeniden deneyin.",
            >= 500 => "Lütfen biraz sonra yeniden deneyin.",
            _ => "Lütfen sayfayı yenileyip yeniden deneyin."
        };
    }
}
