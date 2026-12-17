namespace MYAcademy_AirbnbProject.Settings
{
    public class GeminiSettings
    {
        public string ApiKey { get; set; } = "";
        public string Model { get; set; } = "gemini-flash-lite-latest";
        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/";
        public int TimeoutSeconds { get; set; } = 60;
    }
}
