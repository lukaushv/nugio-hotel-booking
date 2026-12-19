namespace Nugios.Domain.Models
{
    public class HotelInventory
    {
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public DateOnly StayDate { get; set; }
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public decimal NightlyRate { get; set; }

        public RoomType RoomType { get; set; } = null!;
    }
}
