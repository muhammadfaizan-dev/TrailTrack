USE TrailTrackDB;
GO

-- 1. Pehle confirm karein ke email spelling sahi hai
SELECT * FROM AspNetUsers WHERE Email = 'mii@gmail.com';

-- 2. Role ko force update karein
UPDATE AspNetUsers
SET Role = 'Admin'
WHERE Email = 'fm4205302@gmail.com';



-- 4. Dobara check karein
SELECT Id, Email, Role FROM AspNetUsers WHERE Email = 'fm4205302@gmail.com';
GO

-- ═══════════════════════════════════════════════════════════════════
--  TrailTrack — Complete Database Seed
--  Server  : HaierY11C\SQLEXPRESS
--  Database: TrailTrackDB
--
--  Yeh file SSMS mein run karo Update-Database ke BAAD
--  Isse Trains, Routes, Schedules, Coaches, Seats sab ban jayenge
-- ═══════════════════════════════════════════════════════════════════

USE TrailTrackDB;
GO

-- ── SAFE CLEANUP (order matters — child tables pehle) ────────────
DELETE FROM BookingSeats;
DELETE FROM Payments;
DELETE FROM Bookings;
DELETE FROM Schedules;
DELETE FROM Seats;
DELETE FROM Coaches;
DELETE FROM Routes;
DELETE FROM Trains;
DELETE FROM Stations;
GO

-- ── RESET IDENTITY ───────────────────────────────────────────────
DBCC CHECKIDENT ('Stations',  RESEED, 0);
DBCC CHECKIDENT ('Trains',    RESEED, 0);
DBCC CHECKIDENT ('Coaches',   RESEED, 0);
DBCC CHECKIDENT ('Seats',     RESEED, 0);
DBCC CHECKIDENT ('Routes',    RESEED, 0);
DBCC CHECKIDENT ('Schedules', RESEED, 0);
GO

-- ════════════════════════════════════════════════════════════════
--  1. STATIONS
-- ════════════════════════════════════════════════════════════════
INSERT INTO Stations (Name, City, Code) VALUES
('Karachi Cantonment',  'KARACHI',     'KCT'),
('Karachi City',        'KARACHI',     'KC'),
('Lahore Junction',     'LAHORE',      'LHR'),
('Rawalpindi',          'RAWALPINDI',  'RWP'),
('Islamabad',           'ISLAMABAD',   'ISB'),
('Peshawar Cantonment', 'PESHAWAR',    'PWR'),
('Quetta',              'QUETTA',      'QTA'),
('Multan Cantonment',   'MULTAN',      'MLT'),
('Faisalabad',          'FAISALABAD',  'LYP'),
('Hyderabad',           'HYDERABAD',   'HYD'),
('Sukkur',              'SUKKUR',      'SUK'),
('Bahawalpur',          'BAHAWALPUR',  'BWP');
GO
-- IDs: KCT=1, KC=2, LHR=3, RWP=4, ISB=5, PWR=6, QTA=7, MLT=8, LYP=9, HYD=10, SUK=11, BWP=12

-- ════════════════════════════════════════════════════════════════
--  2. TRAINS
-- ════════════════════════════════════════════════════════════════
INSERT INTO Trains (TrainNumber, TrainName, IsActive, TotalCoaches) VALUES
('14UP', 'Karachi Express',     1, 12),
('1DN',  'Lahore Express',      1, 14),
('7UP',  'Khyber Mail',         1, 16),
('31UP', 'Islamabad Express',   1, 10),
('15UP', 'Quetta Express',      1, 12),
('25UP', 'Awam Express',        1, 18),
('3UP',  'Tezgam',              1, 14),
('21UP', 'Green Line Express',  1, 16);
GO
-- IDs: 1..8

-- ════════════════════════════════════════════════════════════════
--  3. COACHES  (Economy, Business, First per train)
-- ════════════════════════════════════════════════════════════════
-- Train 1 - Karachi Express
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(1,'A-1','Economy',60),(1,'A-2','Economy',60),(1,'B-1','Business',40),(1,'C-1','First',30);
-- Train 2 - Lahore Express
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(2,'A-1','Economy',60),(2,'A-2','Economy',60),(2,'B-1','Business',40),(2,'C-1','First',30);
-- Train 3 - Khyber Mail
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(3,'A-1','Economy',60),(3,'A-2','Economy',60),(3,'A-3','Economy',60),(3,'B-1','Business',40),(3,'C-1','First',30);
-- Train 4 - Islamabad Express
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(4,'A-1','Economy',60),(4,'A-2','Economy',60),(4,'B-1','Business',40),(4,'C-1','First',30);
-- Train 5 - Quetta Express
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(5,'A-1','Economy',60),(5,'A-2','Economy',60),(5,'B-1','Business',40),(5,'C-1','First',30);
-- Train 6 - Awam Express
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(6,'A-1','Economy',60),(6,'A-2','Economy',60),(6,'A-3','Economy',60),(6,'B-1','Business',40);
-- Train 7 - Tezgam
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(7,'A-1','Economy',60),(7,'A-2','Economy',60),(7,'B-1','Business',40),(7,'C-1','First',30);
-- Train 8 - Green Line
INSERT INTO Coaches (TrainId, CoachNumber, CoachType, TotalSeats) VALUES
(8,'A-1','Economy',60),(8,'A-2','Economy',60),(8,'B-1','Business',40),(8,'C-1','First',30);
GO

-- ════════════════════════════════════════════════════════════════
--  4. SEATS  (10 seats per coach for demo — fast insert)
-- ════════════════════════════════════════════════════════════════
-- Generate seats for all coaches
DECLARE @CoachId INT = 1;
DECLARE @MaxCoach INT;
SELECT @MaxCoach = MAX(CoachId) FROM Coaches;

-- 3. Run the loop logic (NO 'GO' between declare and here)
WHILE @CoachId <= @MaxCoach
BEGIN
    DECLARE @s INT = 1;
    DECLARE @Total INT;
   
    SELECT @Total = TotalSeats FROM Coaches WHERE CoachId = @CoachId;
   
    DECLARE @Limit INT = CASE WHEN @Total > 20 THEN 20 ELSE @Total END;
   
    WHILE @s <= @Limit
    BEGIN
        INSERT INTO Seats (CoachId, SeatNumber, SeatRow, SeatColumn, IsWindowSeat)
        VALUES (
            @CoachId,
            CAST(@s AS VARCHAR) + '-' + CAST(@CoachId AS VARCHAR),
            CEILING(@s / 2.0),
            @s % 2,
            CASE WHEN @s % 4 = 1 THEN 1 ELSE 0 END
        );
        SET @s = @s + 1;
    END
   
    SET @CoachId = @CoachId + 1;
END
-- 4. Only put GO at the very end of the entire operation
GO

-- ════════════════════════════════════════════════════════════════
--  5. ROUTES  (OriginStationId, DestinationStationId, DistanceKm, DurationMinutes)
-- ════════════════════════════════════════════════════════════════
INSERT INTO Routes (OriginStationId, DestinationStationId, DistanceKm, DurationMinutes) VALUES
-- Karachi ↔ Lahore
(1, 3, 1286, 1200),   -- RouteId 1
(3, 1, 1286, 1200),   -- RouteId 2
-- Lahore ↔ Rawalpindi
(3, 4, 375,  300),    -- RouteId 3
(4, 3, 375,  300),    -- RouteId 4
-- Lahore ↔ Peshawar
(3, 6, 600,  480),    -- RouteId 5
(6, 3, 600,  480),    -- RouteId 6
-- Karachi ↔ Quetta
(1, 7, 850,  1080),   -- RouteId 7
(7, 1, 850,  1080),   -- RouteId 8
-- Lahore ↔ Multan
(3, 8, 340,  270),    -- RouteId 9
(8, 3, 340,  270),    -- RouteId 10
-- Karachi ↔ Hyderabad
(1, 10, 160, 150),    -- RouteId 11
(10, 1, 160, 150),    -- RouteId 12
-- Rawalpindi ↔ Peshawar
(4, 6, 178,  150),    -- RouteId 13
(6, 4, 178,  150),    -- RouteId 14
-- Lahore ↔ Faisalabad
(3, 9, 130,  120),    -- RouteId 15
(9, 3, 130,  120),    -- RouteId 16
-- Karachi ↔ Sukkur
(1, 11, 475, 420),    -- RouteId 17
(11, 1, 475, 420),    -- RouteId 18
-- Multan ↔ Bahawalpur
(8, 12, 100, 90),     -- RouteId 19
(12, 8, 100, 90);     -- RouteId 20
GO

---- ════════════════════════════════════════════════════════════════
--  6. SCHEDULES  (TrainId, RouteId, Departure, Arrival, Days, Fares)
-- ════════════════════════════════════════════════════════════════
INSERT INTO Schedules (TrainId, RouteId, DepartureTime, ArrivalTime, DaysOfOperation, FareEconomy, FareBusiness, FareFirst) VALUES

-- Karachi Express: Karachi → Lahore & return
(1, 1, '08:00', '04:00', 'Daily', 1500, 2500, 3800), -- 28:00 -> 04:00 AM Next Day
(1, 2, '10:00', '06:00', 'Daily', 1500, 2500, 3800), -- 30:00 -> 06:00 AM Next Day

-- Lahore Express: Lahore → Rawalpindi & return
(2, 3, '07:00', '12:00', 'Daily', 600, 1000, 1500),
(2, 4, '14:00', '19:00', 'Daily', 600, 1000, 1500),

-- Khyber Mail: Lahore → Peshawar & return
(3, 5, '06:00', '14:00', 'Daily', 900, 1500, 2200),
(3, 6, '16:00', '00:00', 'Daily', 900, 1500, 2200), -- 24:00 -> 00:00 Midnight

-- Islamabad Express: Rawalpindi → Lahore & return
(4, 4, '09:00', '14:00', 'Daily', 600, 1000, 1500),
(4, 3, '15:00', '20:00', 'Daily', 600, 1000, 1500),

-- Quetta Express: Karachi → Quetta & return
(5, 7, '07:30', '01:30', 'Daily', 1200, 2000, 3000), -- 25:30 -> 01:30 AM Next Day
(5, 8, '09:00', '03:00', 'Daily', 1200, 2000, 3000), -- 27:00 -> 03:00 AM Next Day

-- Awam Express: Karachi → Lahore (cheaper fares)
(6, 1, '18:00', '14:00', 'Daily', 1100, 1800, 2700), -- 38:00 -> 02:00 PM Next Day
(6, 2, '20:00', '16:00', 'Daily', 1100, 1800, 2700), -- 40:00 -> 04:00 PM Next Day

-- Tezgam: Lahore → Multan & return
(7, 9,  '08:00', '12:30', 'Daily', 500,  900, 1400),
(7, 10, '13:00', '17:30', 'Daily', 500,  900, 1400),

-- Green Line: Karachi → Hyderabad & return
(8, 11, '07:00', '09:30', 'Daily', 350,  600,  900),
(8, 12, '10:00', '12:30', 'Daily', 350,  600,  900),

-- Extra: Rawalpindi → Peshawar & return
(3, 13, '10:00', '12:30', 'Daily', 400,  700, 1100),
(3, 14, '14:00', '16:30', 'Daily', 400,  700, 1100),

-- Extra: Lahore → Faisalabad & return
(7, 15, '07:00', '09:00', 'Mon-Wed-Fri', 300,  500,  800),
(7, 16, '10:00', '12:00', 'Mon-Wed-Fri', 300,  500,  800),

-- Extra: Karachi → Sukkur
(6, 17, '08:00', '15:00', 'Daily', 700, 1200, 1800),
(6, 18, '16:00', '23:00', 'Daily', 700, 1200, 1800),

-- Extra: Multan → Bahawalpur
(7, 19, '09:00', '10:30', 'Daily', 250,  450,  700),
(7, 20, '11:00', '12:30', 'Daily', 250,  450,  700);
GO
SELECT TOP 10 FareEconomy, FareBusiness, FareFirst FROM Schedules;
-- ════════════════════════════════════════════════════════════════
--  VERIFY
-- ════════════════════════════════════════════════════════════════
SELECT 'Stations'  AS TableName, COUNT(*) AS Total FROM Stations  UNION ALL
SELECT 'Trains',                  COUNT(*)          FROM Trains    UNION ALL
SELECT 'Coaches',                 COUNT(*)          FROM Coaches   UNION ALL
SELECT 'Seats',                   COUNT(*)          FROM Seats     UNION ALL
SELECT 'Routes',                  COUNT(*)          FROM Routes    UNION ALL
SELECT 'Schedules',               COUNT(*)          FROM Schedules;
GO

PRINT '✅ Data insert ho gaya! Ab search karega to trains milenge.';
GO