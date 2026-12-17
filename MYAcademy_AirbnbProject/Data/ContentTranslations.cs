using System.Globalization;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Data
{
    public static class ContentTranslations
    {
        public static readonly Dictionary<string, (string NameEn, string NameIt, string DescriptionEn, string DescriptionIt)> Categories = new()
        {
            ["Tarihi Daire"] = ("Historic Apartment", "Appartamento storico", "Characterful apartments with high ceilings in classic Milan buildings.", "Appartamenti di carattere con soffitti alti in palazzi milanesi classici."),
            ["Tasarım Loft"] = ("Design Loft", "Loft di design", "Spacious, design-led lofts with an industrial feel.", "Loft spaziosi e di design dal carattere industriale."),
            ["Penthouse"] = ("Penthouse", "Attico", "Top-floor apartments with terraces and city views.", "Appartamenti all'ultimo piano con terrazza e vista sulla città."),
            ["Stüdyo"] = ("Studio", "Monolocale", "Practical and affordable studios for short stays.", "Monolocali pratici ed economici per soggiorni brevi."),
            ["Aile Evi"] = ("Family Home", "Casa per famiglie", "Spacious, well-equipped homes for larger families.", "Case spaziose e ben attrezzate per famiglie numerose."),
            ["Kanal Evi"] = ("Canal House", "Casa sul Naviglio", "Homes overlooking the Navigli canals, right in the heart of the social scene.", "Case affacciate sui Navigli, nel cuore della vita sociale.")
        };

        public static readonly Dictionary<string, (string En, string It)> DistrictDescriptions = new()
        {
            ["Duomo"] = ("The heart of the city, with the cathedral, the Galleria and shopping streets.", "Il cuore della città, con la cattedrale, la Galleria e le vie dello shopping."),
            ["Brera"] = ("A bohemian neighbourhood of art galleries and cobbled streets.", "Un quartiere bohémien di gallerie d'arte e strade acciottolate."),
            ["Navigli"] = ("Famous for canal-side restaurants and nightlife.", "Famoso per i ristoranti lungo i canali e la vita notturna."),
            ["Porta Nuova"] = ("Modern Milan, with skyscrapers and the Bosco Verticale.", "La Milano moderna, con i grattacieli e il Bosco Verticale."),
            ["Isola"] = ("A young, lively neighbourhood of local cafés and street art.", "Un quartiere giovane e vivace, tra caffè e street art."),
            ["Tortona"] = ("The hub of Design Week, full of showrooms and studios.", "Il centro della Design Week, tra showroom e studi."),
            ["Porta Romana"] = ("A quiet, elegant residential area near Fondazione Prada.", "Una zona residenziale tranquilla ed elegante vicino alla Fondazione Prada."),
            ["Città Studi"] = ("A quiet, affordable area close to the universities.", "Una zona tranquilla ed economica vicino alle università.")
        };

        public static readonly Dictionary<string, (string En, string It)> Amenities = new()
        {
            ["Wi-Fi"] = ("Wi-Fi", "Wi-Fi"),
            ["Klima"] = ("Air conditioning", "Aria condizionata"),
            ["Tam Donanımlı Mutfak"] = ("Fully equipped kitchen", "Cucina attrezzata"),
            ["Çamaşır Makinesi"] = ("Washing machine", "Lavatrice"),
            ["Otopark"] = ("Parking", "Parcheggio"),
            ["Asansör"] = ("Elevator", "Ascensore"),
            ["Balkon / Teras"] = ("Balcony / Terrace", "Balcone / Terrazza"),
            ["Merkezi Isıtma"] = ("Central heating", "Riscaldamento centralizzato"),
            ["Akıllı TV"] = ("Smart TV", "Smart TV"),
            ["Çalışma Alanı"] = ("Workspace", "Area di lavoro"),
            ["Evcil Hayvan Kabul"] = ("Pets allowed", "Animali ammessi"),
            ["Kahve Makinesi"] = ("Coffee machine", "Macchina del caffè")
        };

        public static readonly Dictionary<string, (string En, string It)> HouseTitles = new()
        {
            ["Duomo Manzaralı Tarihi Daire"] = ("Historic Apartment with Duomo View", "Appartamento storico con vista sul Duomo"),
            ["Galleria Yakını Lüks Penthouse"] = ("Luxury Penthouse near the Galleria", "Attico di lusso vicino alla Galleria"),
            ["Via Dante Şık Stüdyo"] = ("Chic Studio on Via Dante", "Monolocale chic in Via Dante"),
            ["Mazzini Klasik Aile Dairesi"] = ("Classic Family Apartment on Via Mazzini", "Appartamento classico per famiglie in Via Mazzini"),
            ["Brera Sanat Sokağında Tarihi Daire"] = ("Historic Apartment on Brera's Art Street", "Appartamento storico nella via dell'arte di Brera"),
            ["Solferino Tasarım Loftu"] = ("Solferino Design Loft", "Loft di design in Via Solferino"),
            ["Brera Çatı Katı Penthouse"] = ("Brera Rooftop Penthouse", "Attico sui tetti di Brera"),
            ["Garibaldi Butik Stüdyo"] = ("Garibaldi Boutique Studio", "Monolocale boutique a Garibaldi"),
            ["Naviglio Grande Kanal Evi"] = ("Naviglio Grande Canal House", "Casa sul Naviglio Grande"),
            ["Darsena Manzaralı Kanal Dairesi"] = ("Canal Apartment with Darsena View", "Appartamento con vista sulla Darsena"),
            ["Navigli Bohem Loft"] = ("Bohemian Loft in Navigli", "Loft bohémien ai Navigli"),
            ["Ticinese Ekonomik Stüdyo"] = ("Budget Studio in Ticinese", "Monolocale economico in zona Ticinese"),
            ["Gae Aulenti Gökdelen Penthouse"] = ("Gae Aulenti Skyscraper Penthouse", "Attico in grattacielo a Gae Aulenti"),
            ["Porta Nuova Modern Loft"] = ("Modern Loft in Porta Nuova", "Loft moderno a Porta Nuova"),
            ["Bosco Verticale Yakını Aile Evi"] = ("Family Home near Bosco Verticale", "Casa per famiglie vicino al Bosco Verticale"),
            ["Isola Yeşil Teraslı Loft"] = ("Isola Loft with Green Terrace", "Loft con terrazza verde a Isola"),
            ["Isola Mahalle Stüdyosu"] = ("Isola Neighbourhood Studio", "Monolocale di quartiere a Isola"),
            ["Pastrengo Geniş Aile Dairesi"] = ("Spacious Family Apartment on Via Pastrengo", "Ampio appartamento per famiglie in Via Pastrengo"),
            ["Tortona Tasarım Bölgesi Loftu"] = ("Loft in the Tortona Design District", "Loft nel distretto del design di Tortona"),
            ["Savona Endüstriyel Stüdyo"] = ("Industrial Studio on Via Savona", "Monolocale industriale in Via Savona"),
            ["Porta Romana Tarihi Konak Dairesi"] = ("Historic Mansion Apartment in Porta Romana", "Appartamento in palazzo storico a Porta Romana"),
            ["Monte Nero Aile Evi"] = ("Monte Nero Family Home", "Casa per famiglie in Viale Monte Nero"),
            ["Porta Romana Teraslı Penthouse"] = ("Porta Romana Penthouse with Terrace", "Attico con terrazza a Porta Romana"),
            ["Città Studi Öğrenci Dostu Stüdyo"] = ("Student-Friendly Studio in Città Studi", "Monolocale per studenti a Città Studi"),
            ["Leonardo Meydanı Aile Dairesi"] = ("Family Apartment on Piazza Leonardo", "Appartamento per famiglie in Piazza Leonardo")
        };

        public static string TurkishHouseDescription(House h, string district, string category) =>
            $"{district} bölgesinde, {h.SquareMeters} m² büyüklüğünde {category.ToLower(new CultureInfo("tr-TR"))}. " +
            $"{h.BedroomCount} yatak odası, {h.BedCount} yatak ve {h.BathroomCount} banyo ile {h.GuestCapacity} misafire kadar konaklama sunar.";

        public static string EnglishHouseDescription(House h, string district, string category) =>
            $"{category} of {h.SquareMeters} m² in {district}, with {Count(h.BedroomCount, "bedroom", "bedrooms")}, " +
            $"{Count(h.BedCount, "bed", "beds")} and {Count(h.BathroomCount, "bathroom", "bathrooms")}, sleeping up to {Count(h.GuestCapacity, "guest", "guests")}.";

        public static string ItalianHouseDescription(House h, string district, string category) =>
            $"{category} di {h.SquareMeters} m² a {district}, con {Count(h.BedroomCount, "camera", "camere")}, " +
            $"{Count(h.BedCount, "letto", "letti")} e {Count(h.BathroomCount, "bagno", "bagni")}, per {Count(h.GuestCapacity, "ospite", "ospiti")} al massimo.";

        private static string Count(int n, string one, string many) => $"{n} {(n == 1 ? one : many)}";
    }
}
