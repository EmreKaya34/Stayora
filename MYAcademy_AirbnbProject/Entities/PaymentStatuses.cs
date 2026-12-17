namespace MYAcademy_AirbnbProject.Entities
{
    public static class PaymentStatuses
    {
        public const string Unpaid = "Unpaid";     
        public const string Paid = "Paid";          
        public const string Refunded = "Refunded"; 

        public static readonly string[] All = { Unpaid, Paid, Refunded };
        public static string Label(string? status) => status switch
        {
            Unpaid => "Ödenmedi",
            Paid => "Ödendi",
            Refunded => "İade edildi",
            _ => status ?? "—"
        };
    }
}