namespace MYAcademy_AirbnbProject.Entities
{
    public static class ReviewStatuses
    {
        public const string Pending = "Pending";   
        public const string Approved = "Approved"; 
        public const string Hidden = "Hidden";       

        public static readonly string[] All = { Pending, Approved, Hidden };
        public static string Normalize(string? value) => (value ?? "").Trim().ToLowerInvariant() switch
        {
            "approved" or "onaylandı" or "onaylandi" or "yayında" => Approved,
            "hidden" or "reddedildi" or "gizlendi" or "rejected" => Hidden,
            _ => Pending
        };

        public static string Label(string? status) => Normalize(status) switch
        {
            Approved => "Onaylandı",
            Hidden => "Gizlendi",
            _ => "Onay bekliyor"
        };
    }
}