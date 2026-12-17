namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public class AiResult<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public string? Error { get; init; }

        public static AiResult<T> Ok(T data) => new() { Success = true, Data = data };
        public static AiResult<T> Fail(string error) => new() { Success = false, Error = error };
    }

    public static class AiErrors
    {
        public const string NotConfigured = "Yapay zekâ servisi yapılandırılmamış. API anahtarını ekleyin.";
        public const string Unavailable = "Yapay zekâ servisi şu an yanıt vermiyor. Lütfen biraz sonra tekrar deneyin.";
        public const string RateLimited = "Yapay zekâ kullanım sınırına ulaşıldı. Lütfen biraz sonra tekrar deneyin.";
        public const string BadResponse = "Yapay zekâ yanıtı işlenemedi. Lütfen tekrar deneyin.";
    }
}
