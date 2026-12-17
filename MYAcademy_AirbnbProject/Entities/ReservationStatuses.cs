namespace MYAcademy_AirbnbProject.Entities
{
    public static class ReservationStatuses
    {
        public const string Pending = "Pending";      
        public const string Confirmed = "Confirmed";  
        public const string Completed = "Completed";  
        public const string Cancelled = "Cancelled";   

        public static readonly string[] All = { Pending, Confirmed, Completed, Cancelled };
      
        public static string Label(string? status) => status switch
        {
            Pending => "Beklemede",
            Confirmed => "Onaylandı",
            Completed => "Tamamlandı",
            Cancelled => "İptal",
            _ => status ?? "—"
        };   
        public static bool BlocksDates(string? status) => status != Cancelled;
    }
}