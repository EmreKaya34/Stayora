using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; }

        public string DistrictName { get; set; }

        public string Description { get; set; }
        public string? DescriptionEn { get; set; }

        public string? DescriptionIt { get; set; }


        public string ImageUrl { get; set; }

        public double Latitude { get; set; }  

        public double Longitude { get; set; }

        public bool IsShowcase { get; set; }   

        public bool IsActive { get; set; } = true;
    }
}
