USE NugiosLegacyBooking;
GO
CREATE OR ALTER PROCEDURE dbo.CreateBooking
    @HotelId INT,
    @RoomTypeId INT,
    @CustomerId INT,
    @CheckIn DATE,
    @CheckOut DATE,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Available INT;
    DECLARE @TotalPrice DECIMAL(12,2);
    DECLARE @BookingId INT;

    SELECT @Available = MIN(AvailableRooms),
           @TotalPrice = SUM(NightlyRate) * @Quantity
    FROM dbo.HotelInventory
    WHERE HotelId = @HotelId
      AND RoomTypeId = @RoomTypeId
      AND StayDate >= @CheckIn AND StayDate < @CheckOut;

    IF @Available >= @Quantity
    BEGIN
        INSERT INTO dbo.Bookings
            (HotelId, RoomTypeId, CustomerId, CheckInDate, CheckOutDate,
             Quantity, TotalPrice, Currency, Status)
        VALUES (@HotelId, @RoomTypeId, @CustomerId, @CheckIn, @CheckOut,
                @Quantity, @TotalPrice, N'EUR', N'Confirmed');

        SET @BookingId = CONVERT(INT, SCOPE_IDENTITY());

        UPDATE dbo.HotelInventory
        SET AvailableRooms = AvailableRooms - @Quantity
        WHERE HotelId = @HotelId AND RoomTypeId = @RoomTypeId
          AND StayDate >= @CheckIn AND StayDate < @CheckOut;

        SELECT @BookingId AS BookingId, N'Confirmed' AS Status,
               @TotalPrice AS TotalPrice, N'EUR' AS Currency;
    END
    ELSE
    BEGIN
        SELECT -1 AS BookingId, N'Failed' AS Status,
               CAST(0 AS DECIMAL(12,2)) AS TotalPrice, N'EUR' AS Currency;
    END;
END;
GO
