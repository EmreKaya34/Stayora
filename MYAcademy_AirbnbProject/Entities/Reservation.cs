using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReservationId { get; set; }

        public string HouseId { get; set; }         

        public string AppUserId { get; set; }        

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public decimal PricePerNight { get; set; }  

        public int NightCount { get; set; }          

        public decimal TotalPrice { get; set; }      
        // Ödeme
        public string PaymentMethod { get; set; }   

        public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;

        // Durum
        public string Status { get; set; } = ReservationStatuses.Pending;

        public string Note { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? CancelledDate { get; set; } 
    }
}