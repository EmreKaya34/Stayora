namespace MYAcademy_AirbnbProject.Entities
{
    public static class PaymentMethods
    {
        public const string Card = "Kart";
        public const string Transfer = "Havale";
        public const string Cash = "Nakit";

        public static readonly string[] All = { Card, Transfer, Cash };
    }
}