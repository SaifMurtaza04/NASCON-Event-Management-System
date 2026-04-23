create database nascon;
use nascon;
-- 1. Create Database

-- 2. User Management
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Role NVARCHAR(50) CHECK (Role IN ('Admin', 'Organizer', 'Participant', 'Sponsor', 'Judge')),
    Email NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);
-- 3. Venues
CREATE TABLE Venues (
    VenueID INT PRIMARY KEY IDENTITY(1,1),
    VenueName NVARCHAR(100),
    Location NVARCHAR(100),
    Capacity INT
);

-- 4. Events
CREATE TABLE Events (
    EventID INT PRIMARY KEY IDENTITY(1,1),
    EventName NVARCHAR(100),
    Description NVARCHAR(MAX),
    Category NVARCHAR(50),
    MaxParticipants INT,
    RegistrationFee DECIMAL(10,2),
    Date DATETIME,
    VenueID INT FOREIGN KEY REFERENCES Venues(VenueID),
    OrganizerID INT FOREIGN KEY REFERENCES Users(UserID)
);

select * from Events;
use nascon;
-- 5. Event Registration
CREATE TABLE EventRegistrations (
    RegistrationID INT PRIMARY KEY IDENTITY(1,1),
    EventID INT FOREIGN KEY REFERENCES Events(EventID),
    ParticipantID INT FOREIGN KEY REFERENCES Users(UserID),
    TeamName NVARCHAR(100) NULL,
    RegisteredAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE TeamMembers (
    TeamMemberID INT PRIMARY KEY IDENTITY(1,1),
    RegistrationID INT FOREIGN KEY REFERENCES EventRegistrations(RegistrationID),
    ParticipantID INT NOT NULL
);

-- 7. Scores
CREATE TABLE EventScores (
    ScoreID INT PRIMARY KEY IDENTITY(1,1),
    RegistrationID INT FOREIGN KEY REFERENCES EventRegistrations(RegistrationID),
    JudgeID INT FOREIGN KEY REFERENCES Users(UserID),
    Score DECIMAL(5,2)
);

CREATE TABLE EventJudges (
    EventJudgeID INT PRIMARY KEY IDENTITY(1,1),
    EventID INT FOREIGN KEY REFERENCES Events(EventID),
    JudgeID INT FOREIGN KEY REFERENCES Users(UserID)
);

-- 8. Sponsors
CREATE TABLE Sponsors (
    SponsorID INT PRIMARY KEY IDENTITY(1,1),
    CompanyName NVARCHAR(100),
    Package NVARCHAR(50),
    AmountPaid DECIMAL(10,2),
    ContactPerson NVARCHAR(100),
    ContactEmail NVARCHAR(100)
);

CREATE TABLE SponsorshipPackages (
    PackageID INT PRIMARY KEY IDENTITY(1,1),
    PackageName NVARCHAR(50), -- Example: Title Sponsor, Gold Sponsor, etc.
    Benefits TEXT,            -- A description of the benefits of each package
    Price DECIMAL(10, 2),     -- The cost of the package
    Availability INT          -- The number of packages available (for tracking)
);
CREATE TABLE SponsorshipContracts (
    ContractID INT PRIMARY KEY IDENTITY(1,1),
    SponsorID INT,             -- Foreign Key to Sponsors
    PackageID INT,             -- Foreign Key to SponsorshipPackages
    ContractDate DATETIME,     -- Date the contract was signed
    Status NVARCHAR(50)        -- Contract status (e.g., Pending, Signed)
);

CREATE TABLE SponsorshipPayments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    SponsorID INT,             -- Foreign Key to Sponsors
    PackageID INT,             -- Foreign Key to SponsorshipPackages
    Amount DECIMAL(10, 2),     -- Amount paid by the sponsor
    PaymentDate DATETIME,      -- Date the payment was made
    Status NVARCHAR(50)        -- Payment status (e.g., Pending, Completed)
);

CREATE TABLE BrandPromotions (
    PromotionID INT PRIMARY KEY IDENTITY(1,1),
    SponsorID INT,             -- Foreign Key to Sponsors
    EventID INT,               -- Foreign Key to Events
    PromotionDetails TEXT,     -- Details of the promotion (e.g., "Sponsor banner at the entrance")
    DatePromoted DATETIME      -- Date the promotion was made
);

select * from Events

-- 9. Accommodation
CREATE TABLE Accommodations (
    AccommodationID INT PRIMARY KEY IDENTITY(1,1),
    ParticipantID INT FOREIGN KEY REFERENCES Users(UserID),
    RoomNumber NVARCHAR(10),
    NumberOfPeople INT,
    BudgetCategory NVARCHAR(50)
);

CREATE TABLE Rooms (
    RoomNumber NVARCHAR(10) PRIMARY KEY,
    Capacity INT, -- Maximum people the room can hold
    BudgetCategory NVARCHAR(50), -- e.g., Economy, Standard, Deluxe
    IsOccupied BIT DEFAULT 0
);


-- 10. Payments
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Amount DECIMAL(10,2),
    PaymentType NVARCHAR(50), -- Registration, Sponsorship, Accommodation
    PaidAt DATETIME DEFAULT GETDATE()
);


select * from Payments;

ALTER TABLE Payments
ADD EventID INT;

ALTER TABLE Payments
ADD CONSTRAINT FK_Payments_EventID FOREIGN KEY (EventID) REFERENCES Events(EventID);

ALTER TABLE Payments
ADD ReceiptPath NVARCHAR(255);

ALTER TABLE Payments
ADD Status NVARCHAR(20) DEFAULT 'Pending';

ALTER TABLE Payments
ALTER COLUMN PaidAt DATETIME NULL;


USE nascon;
GO

CREATE PROCEDURE AutoGenerateEventSchedule
AS
BEGIN
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @EventID INT, @Counter INT = 0;

    DECLARE event_cursor CURSOR FOR
    SELECT EventID FROM Events ORDER BY EventID;

    OPEN event_cursor;
    FETCH NEXT FROM event_cursor INTO @EventID;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        UPDATE Events
        SET Date = DATEADD(DAY, @Counter, @Today)
        WHERE EventID = @EventID;

        SET @Counter = @Counter + 1;
        FETCH NEXT FROM event_cursor INTO @EventID;
    END

    CLOSE event_cursor;
    DEALLOCATE event_cursor;
END;
GO

INSERT INTO EventRegistrations (EventID, ParticipantID, TeamName)
VALUES (@eventId, @participantId, NULL);




CREATE TABLE PaymentLogs (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    PaymentID INT NOT NULL,
    UserID INT NOT NULL,
    PaidAt DATETIME NOT NULL,
    LoggedAt DATETIME DEFAULT GETDATE()
);


CREATE TRIGGER trg_PaymentMarkedPaid
ON Payments
AFTER UPDATE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted WHERE Status = 'Paid')
    BEGIN
        INSERT INTO PaymentLogs (PaymentID, UserID, PaidAt)
        SELECT PaymentID, UserID, PaidAt
        FROM inserted
        WHERE Status = 'Paid';
    END
END;

select * from Payments;


EXEC sp_help 'Payments';
ALTER TABLE Payments
ADD Receipt VARBINARY(MAX) NULL


CREATE TRIGGER trg_UpdatePaymentStatus
ON Payments
AFTER UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT * FROM inserted i
        WHERE i.Status = 'Paid'
    )
    BEGIN
        UPDATE er
        SET er.PaymentStatus = 'Paid'
        FROM EventRegistrations er
        JOIN inserted i ON er.ParticipantID = i.UserID AND er.EventID = i.EventID;
    END
END;

ALTER TABLE EventRegistrations
ADD PaymentStatus VARCHAR(20) DEFAULT 'Pending';



ALTER TABLE SponsorshipPayments
ADD ReceiptPath NVARCHAR(255), IsConfirmed BIT DEFAULT 0;
