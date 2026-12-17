namespace MYAcademy_AirbnbProject.Helpers
{

    public static class CustomerSegments
    {
        public const string Vip = "Vip";
        public const string New = "New";
        public const string Standard = "Standard";

        public const decimal VipSpendThreshold = 2500m;   
        public const int NewCustomerDays = 60;            

        public static string Decide(decimal totalSpend, DateTime createdDate, DateTime today)
        {
            if (totalSpend >= VipSpendThreshold) return Vip;
            if ((today.Date - createdDate.Date).TotalDays <= NewCustomerDays) return New;
            return Standard;
        }
        public static string Label(string segment) => segment switch
        {
            Vip => "VIP",
            New => "Yeni",
            _ => "Standart"
        };
    }
}