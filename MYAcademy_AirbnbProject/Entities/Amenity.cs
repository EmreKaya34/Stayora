using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Amenity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AmenityId { get; set; }

        public string AmenityName { get; set; }
        public string? AmenityNameEn { get; set; }

        public string? AmenityNameIt { get; set; }


        public string Icon { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
