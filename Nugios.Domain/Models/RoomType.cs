namespace Nugios.Domain.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public required string Name { get; set; }
        public Hotel Hotel { get; set; } = null!;
    }
}
