USE master;
GO
IF DB_ID(N'NugiosLegacyBooking') IS NULL
    CREATE DATABASE NugiosLegacyBooking;
GO
USE NugiosLegacyBooking;
GO
CREATE TABLE dbo.Hotels (
    Id INT NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NOT NULL
);
GO
CREATE TABLE dbo.RoomTypes (
    Id INT NOT NULL PRIMARY KEY,
    HotelId INT NOT NULL REFERENCES dbo.Hotels(Id),
    Name NVARCHAR(100) NOT NULL
);
GO
CREATE TABLE dbo.HotelInventory (
    HotelId INT NOT NULL REFERENCES dbo.Hotels(Id),
    RoomTypeId INT NOT NULL REFERENCES dbo.RoomTypes(Id),
    StayDate DATE NOT NULL,
    TotalRooms INT NOT NULL,
    AvailableRooms INT NOT NULL,
    NightlyRate DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (HotelId, RoomTypeId, StayDate)
);
GO
CREATE TABLE dbo.Bookings (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HotelId INT NOT NULL REFERENCES dbo.Hotels(Id),
    RoomTypeId INT NOT NULL REFERENCES dbo.RoomTypes(Id),
    CustomerId INT NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(12,2) NOT NULL,
    Currency NVARCHAR(3) NOT NULL DEFAULT 'EUR',
    Status NVARCHAR(20) NOT NULL DEFAULT 'Confirmed',
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
