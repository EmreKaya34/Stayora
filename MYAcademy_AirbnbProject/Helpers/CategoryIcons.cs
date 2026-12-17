namespace MYAcademy_AirbnbProject.Helpers
{

    public static class CategoryIcons
    {
        public static readonly IReadOnlyDictionary<string, (string Label, string Svg)> All =
            new Dictionary<string, (string Label, string Svg)>
            {
                ["home"] = ("Ev", "<path d='M3.5 11L12 4l8.5 7M5.5 9.5V20h13V9.5M10 20v-5h4v5'/>"),
                ["beach"] = ("Plaj", "<path d='M4 11a8 8 0 0116 0H4z'/><path d='M12 11v8.5M3 20.5c2-1.2 4-1.2 6 0s4 1.2 6 0 4-1.2 6 0'/>"),
                ["mountain"] = ("Dağ", "<path d='M2.5 19.5L9 8l4 7 2.5-4 6 8.5z'/><path d='M7.2 11.2L9 12.5l1.6-1.3'/>"),
                ["city"] = ("Şehir", "<path d='M4 20.5V8h6v12.5M10 20.5V4h7v16.5M17 20.5V11h3.5v9.5M2.5 20.5h19M6.5 11h1M6.5 14h1M6.5 17h1M12.5 7h2M12.5 10h2M12.5 13h2M12.5 16h2'/>"),
                ["pool"] = ("Havuz", "<path d='M8 15V5.5a2 2 0 014 0M16 15V5.5a2 2 0 00-4 0M8 9h8M8 12.5h8M3 18c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0'/>"),
                ["lake"] = ("Göl", "<path d='M3 9c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0M3 13.5c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0M3 18c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0'/>"),
                ["forest"] = ("Orman", "<path d='M12 3l5 7h-3l4 6H6l4-6H7l5-7zM12 16v5'/>"),
                ["historic"] = ("Tarihi", "<path d='M3 9.5L12 4l9 5.5M4.5 9.5h15M6 9.5v8M10 9.5v8M14 9.5v8M18 9.5v8M4.5 17.5h15M3.5 20.5h17'/>"),
                ["luxury"] = ("Lüks", "<path d='M12 3.5l2.6 5.3 5.9.9-4.3 4.1 1 5.8L12 16.9l-5.2 2.7 1-5.8-4.3-4.1 5.9-.9L12 3.5z'/>"),
                ["family"] = ("Aile", "<circle cx='9' cy='8' r='3.3'/><path d='M3 19.5c.9-3.1 3.2-4.8 6-4.8s5.1 1.7 6 4.8M16 4.9a3.2 3.2 0 010 6.2M18.3 14.8c1.5.7 2.4 2.2 2.8 4.7'/>"),
                ["ski"] = ("Kayak", "<path d='M12 3v18M4.2 7.5l15.6 9M4.2 16.5l15.6-9M9.5 4.5L12 6.5l2.5-2M9.5 19.5L12 17.5l2.5 2'/>"),
                ["cabin"] = ("Kamp", "<path d='M3 20.5L12 4l9 16.5zM9 20.5l3-5.5 3 5.5'/>")
            };

        public static string Svg(string? key) =>
            key != null && All.TryGetValue(key, out var icon)
                ? icon.Svg
                : "<circle cx='12' cy='12' r='8' stroke-dasharray='2 3'/>";
    }
}
