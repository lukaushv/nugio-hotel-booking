USE NugiosLegacyBooking;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Hotels (Id, Name, City) VALUES
    (1, N'Old Town Hotel', N'Tbilisi'),
    (2, N'Seaside Hotel', N'Batumi');

INSERT INTO dbo.RoomTypes (Id, HotelId, Name) VALUES
    (101, 1, N'Standard'), (102, 1, N'Deluxe'),
    (201, 2, N'Standard'), (202, 2, N'Suite');

DECLARE @Today DATE = CONVERT(DATE, SYSUTCDATETIME());
DECLARE @Day INT = 1;
WHILE @Day <= 14
BEGIN
    INSERT INTO dbo.HotelInventory
        (HotelId, RoomTypeId, StayDate, TotalRooms, AvailableRooms, NightlyRate)
    VALUES
        (1, 101, DATEADD(DAY, @Day, @Today), CASE WHEN @Day = 3 THEN 1 ELSE 5 END,
            CASE WHEN @Day = 3 THEN 1 WHEN @Day <= 2 THEN 4 ELSE 5 END,
            CASE WHEN @Day = 2 THEN 110.00 ELSE 90.00 END),
        (2, 201, DATEADD(DAY, @Day, @Today), 8, 8, 75.00),
        (2, 202, DATEADD(DAY, @Day, @Today), CASE WHEN @Day = 2 THEN 0 ELSE 2 END,
            CASE WHEN @Day = 2 THEN 0 ELSE 2 END, 180.00);

    IF @Day <> 3
    BEGIN
        INSERT INTO dbo.HotelInventory
            (HotelId, RoomTypeId, StayDate, TotalRooms, AvailableRooms, NightlyRate)
        VALUES (1, 102, DATEADD(DAY, @Day, @Today), 3, 3, 140.00);
    END;
    SET @Day += 1;
END;

INSERT INTO dbo.Bookings
    (HotelId, RoomTypeId, CustomerId, CheckInDate, CheckOutDate, Quantity,
     TotalPrice, Currency, Status)
VALUES (1, 101, 1001, DATEADD(DAY, 1, @Today), DATEADD(DAY, 3, @Today),
        1, 200.00, N'EUR', N'Confirmed');

COMMIT TRANSACTION;
SELECT @Today AS SeedDateUtc;
GO
