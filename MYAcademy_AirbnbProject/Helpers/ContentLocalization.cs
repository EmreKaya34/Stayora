using System.Globalization;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Helpers
{
    public static class ContentLocalization
    {
        public static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        public static string Pick(string turkish, string? english, string? italian) => Language switch
        {
            "en" when !string.IsNullOrWhiteSpace(english) => english,
            "it" when !string.IsNullOrWhiteSpace(italian) => italian,
            _ => turkish
        };

        public static Category Localize(this Category x)
        {
            x.CategoryName = Pick(x.CategoryName, x.CategoryNameEn, x.CategoryNameIt);
            x.Description = Pick(x.Description, x.DescriptionEn, x.DescriptionIt);
            return x;
        }

        public static District Localize(this District x)
        {
            x.Description = Pick(x.Description, x.DescriptionEn, x.DescriptionIt);
            return x;
        }

        public static Amenity Localize(this Amenity x)
        {
            x.AmenityName = Pick(x.AmenityName, x.AmenityNameEn, x.AmenityNameIt);
            return x;
        }

        public static House Localize(this House x)
        {
            x.Title = Pick(x.Title, x.TitleEn, x.TitleIt);
            x.Description = Pick(x.Description, x.DescriptionEn, x.DescriptionIt);
            return x;
        }

        public static List<Category> Localize(this List<Category> list) { list.ForEach(x => x.Localize()); return list; }
        public static List<District> Localize(this List<District> list) { list.ForEach(x => x.Localize()); return list; }
        public static List<Amenity> Localize(this List<Amenity> list) { list.ForEach(x => x.Localize()); return list; }
        public static List<House> Localize(this List<House> list) { list.ForEach(x => x.Localize()); return list; }
    }
}
