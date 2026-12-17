namespace MYAcademy_AirbnbProject.Data
{
    public static class StayImages
    {
        private static readonly string[] HousePhotoIds =
        {
            "1484154218962-a197022b5858", "1493809842364-78817add7ffb", "1494203484021-3c454daf695d", "1499955085172-a104c9463ece",
            "1502672260266-1c1ef2d93688", "1505691938895-1758d7feb511", "1505693416388-ac5ce068fe85", "1507089947368-19c1da9775ae",
            "1513584684374-8bab748fbf90", "1513694203232-719a280e022f", "1522708323590-d24dbb6b0267", "1524758631624-e2822e304c36",
            "1536376072261-38c75010e6c9", "1540518614846-7eded433c457", "1552321554-5fefe8c9ef14", "1554995207-c18c203602cb",
            "1556909114-f6e7ad7d3136", "1556911220-bff31c812dba", "1560184897-ae75f418493e", "1560185007-cde436f6a4d0",
            "1560185893-a55cbc8c57e8", "1560448204-e02f11c3d0e2", "1567767292278-a4f21aa2d36e", "1574362848149-11496d93a7c7",
            "1582719508461-905c673771fd", "1583847268964-b28dc8f51f92", "1584622650111-993a426fbf0a", "1586105251261-72a756497a11",
            "1590490360182-c33d57733427", "1595526114035-0d45ed16cfbf", "1598928506311-c55ded91a20c", "1600047509807-ba8f99d2cdde",
            "1600121848594-d8644e57abab", "1600210492486-724fe5c67fb0", "1600489000022-c2086d79f9d4", "1600566752355-35792bedcfea",
            "1600566753190-17f0baa2a6c3", "1600573472550-8090b5e0745e", "1600585154340-be6161a56a0c", "1600607687939-ce8a6c25118c",
            "1611892440504-42a792e24d32", "1615529182904-14819c35db37", "1615874959474-d609969a20ed", "1616486338812-3dadae4b4ace",
            "1616594039964-ae9021a400a0", "1617098900591-3f90928e8c54", "1617806118233-18e1de247200", "1618221195710-dd6b41faaea6",
            "1620626011761-996317b8d101", "1630699144867-37acec97df5a", "1631049307264-da0ec9d70304"
        };

        private static readonly Dictionary<string, string> DistrictPhotoIds = new()
        {
            ["Duomo"] = "1610016302534-6f67f1c968d8",
            ["Navigli"] = "1513581166391-887a96ddeafd"
        };

        public static string Url(string photoId, int width = 1200) =>
            $"https://images.unsplash.com/photo-{photoId}?auto=format&fit=crop&w={width}&q=75";

        public static List<string> ForHouse(int index) =>
            Enumerable.Range(0, 4)
                .Select(k => Url(HousePhotoIds[(index * 4 + k) % HousePhotoIds.Length]))
                .ToList();

        public static string? ForDistrict(string districtName) =>
            DistrictPhotoIds.TryGetValue(districtName, out var photoId) ? Url(photoId) : null;

        public static bool IsPlaceholder(string? url) =>
            !string.IsNullOrWhiteSpace(url) && url.Contains("picsum.photos");
    }
}
