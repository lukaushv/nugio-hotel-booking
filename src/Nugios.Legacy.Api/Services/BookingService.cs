using System.Data;
using Microsoft.Data.SqlClient;
using Nugios.Legacy.Api.Models;

namespace Nugios.Legacy.Api.Services;

public class BookingService(IConfiguration configuration)
{
    private readonly string _connectionString = configuration
        .GetConnectionString("BookingDatabase") ?? "";

    public List<AvailabilityResult> GetAvailability(int hotelId, DateOnly checkIn,
        DateOnly checkOut, int quantity)
    {
        var result = new List<AvailabilityResult>();
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("""
                SELECT r.Id, r.Name, MIN(i.AvailableRooms) AS AvailableRooms,
                       SUM(i.NightlyRate) * @Quantity AS TotalPrice
                FROM dbo.RoomTypes r
                JOIN dbo.HotelInventory i ON i.RoomTypeId = r.Id
                    AND i.HotelId = r.HotelId
                WHERE r.HotelId = @HotelId
                    AND i.StayDate >= @CheckIn AND i.StayDate < @CheckOut
                GROUP BY r.Id, r.Name
                HAVING MIN(i.AvailableRooms) >= @Quantity
                ORDER BY r.Name;
                """, connection);
            command.Parameters.AddWithValue("@HotelId", hotelId);
            command.Parameters.AddWithValue("@CheckIn", checkIn.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@CheckOut", checkOut.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@Quantity", quantity);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new AvailabilityResult
                {
                    RoomTypeId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    AvailableRooms = reader.GetInt32(2),
                    TotalPrice = reader.GetDecimal(3)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        return result;
    }

    public BookingResult CreateBooking(CreateBookingRequest request)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("dbo.CreateBooking", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@HotelId", request.HotelId);
            command.Parameters.AddWithValue("@RoomTypeId", request.RoomTypeId);
            command.Parameters.AddWithValue("@CustomerId", request.CustomerId);
            command.Parameters.AddWithValue("@CheckIn", request.CheckIn.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@CheckOut", request.CheckOut.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@Quantity", request.Quantity);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new BookingResult
                {
                    BookingId = reader.GetInt32(0),
                    Status = reader.GetString(1),
                    TotalPrice = reader.GetDecimal(2),
                    Currency = reader.GetString(3)
                };
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        return new BookingResult { BookingId = -1, Status = "Failed" };
    }

    public BookingDetails? GetBooking(int id)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("""
                SELECT b.Id, b.HotelId, h.Name, b.RoomTypeId, r.Name,
                    b.CustomerId, b.CheckInDate, b.CheckOutDate, b.Quantity,
                    b.TotalPrice, b.Currency, b.Status, b.CreatedAtUtc
                FROM dbo.Bookings b
                JOIN dbo.Hotels h ON h.Id = b.HotelId
                JOIN dbo.RoomTypes r ON r.Id = b.RoomTypeId
                WHERE b.Id = @Id;
                """, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new BookingDetails
            {
                BookingId = reader.GetInt32(0),
                HotelId = reader.GetInt32(1),
                HotelName = reader.GetString(2),
                RoomTypeId = reader.GetInt32(3),
                RoomType = reader.GetString(4),
                CustomerId = reader.GetInt32(5),
                CheckIn = DateOnly.FromDateTime(reader.GetDateTime(6)),
                CheckOut = DateOnly.FromDateTime(reader.GetDateTime(7)),
                Quantity = reader.GetInt32(8),
                TotalPrice = reader.GetDecimal(9),
                Currency = reader.GetString(10),
                Status = reader.GetString(11),
                CreatedAtUtc = DateTime.SpecifyKind(reader.GetDateTime(12), DateTimeKind.Utc)
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }
}
