namespace MYAcademy_AirbnbProject.Helpers
{
    public static class AmenityIcons
    {
        public static readonly IReadOnlyDictionary<string, (string Label, string Svg)> All =
            new Dictionary<string, (string Label, string Svg)>
            {
                ["wifi"] = ("Wi-Fi", "<path d='M2.5 9a14 14 0 0119 0M5.5 12.5a9.5 9.5 0 0113 0M8.5 16a5 5 0 017 0'/><circle cx='12' cy='19' r='1'/>"),
                ["ac"] = ("Klima", "<rect x='3' y='5' width='18' height='8' rx='2'/><path d='M7 10h10M8 17c0 1.5-1 2-1 3M12 16v4M16 17c0 1.5 1 2 1 3'/>"),
                ["kitchen"] = ("Mutfak", "<path d='M4 11h16v3a5 5 0 01-5 5H9a5 5 0 01-5-5v-3zM2 11h2M20 11h2M9 7c0-1 1-1 1-2M12 7c0-1 1-1 1-2M15 7c0-1 1-1 1-2'/>"),
                ["washer"] = ("Çamaşır", "<rect x='4' y='3' width='16' height='18' rx='2'/><circle cx='12' cy='13' r='4.5'/><path d='M7 6.5h2M15 6.5h2'/>"),
                ["parking"] = ("Otopark", "<rect x='3.5' y='3.5' width='17' height='17' rx='3'/><path d='M9.5 17V7h3.5a3 3 0 010 6H9.5'/>"),
                ["elevator"] = ("Asansör", "<rect x='4' y='3' width='16' height='18' rx='2'/><path d='M9 10l3-3 3 3M9 14l3 3 3-3'/>"),
                ["balcony"] = ("Balkon", "<path d='M3 13h18M5 13v7M9 13v7M15 13v7M19 13v7M3 20h18M7 13V5h10v8'/>"),
                ["heating"] = ("Isıtma", "<path d='M10 14.5V5a2 2 0 014 0v9.5a4 4 0 11-4 0z'/><path d='M12 9v7'/>"),
                ["tv"] = ("TV", "<rect x='3' y='5' width='18' height='12' rx='2'/><path d='M8 21h8M12 17v4'/>"),
                ["workspace"] = ("Çalışma", "<rect x='5' y='5' width='14' height='10' rx='1.5'/><path d='M3 19h18'/>"),
                ["pet"] = ("Evcil hayvan", "<circle cx='7' cy='10' r='1.8'/><circle cx='10.5' cy='6.5' r='1.8'/><circle cx='14.5' cy='6.5' r='1.8'/><circle cx='18' cy='10' r='1.8'/><path d='M12 12c-2.5 0-5 3-5 5.2 0 1.6 1.4 2.3 2.8 1.8l1.2-.4a3 3 0 012 0l1.2.4c1.4.5 2.8-.2 2.8-1.8 0-2.2-2.5-5.2-5-5.2z'/>"),
                ["coffee"] = ("Kahve", "<path d='M5 9h11v5a5 5 0 01-5 5h-1a5 5 0 01-5-5V9zM16 10h1.5a2.5 2.5 0 010 5H16M8 3.5c0 1 1 1 1 2M12 3.5c0 1 1 1 1 2'/>")
            };
        public static string Svg(string? key) =>
            key != null && All.TryGetValue(key, out var icon)? icon.Svg: "<circle cx='12' cy='12' r='8' stroke-dasharray='2 3'/>";
    }
}