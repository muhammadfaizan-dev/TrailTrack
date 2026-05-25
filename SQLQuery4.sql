-- ═══════════════════════════════════════════════════════════
--  TrailTrack — Pakistan Railway Stations Data
--  Run this in SSMS after Update-Database
--  Server: HaierY11C\SQLEXPRESS   Database: TrailTrackDB
-- ═══════════════════════════════════════════════════════════

USE TrailTrackDB;
GO

-- Clear existing stations (safe to run multiple times)
DELETE FROM Stations WHERE 1=1;
GO

-- Insert Pakistan Railway Stations
INSERT INTO Stations (Name, City, Code) VALUES
('Karachi Cantonment',     'KARACHI',     'KCT'),
('Karachi City',           'KARACHI',     'KC'),
('Lahore Junction',        'LAHORE',      'LHR'),
('Rawalpindi',             'RAWALPINDI',  'RWP'),
('Islamabad',              'ISLAMABAD',   'ISB'),
('Peshawar Cantonment',    'PESHAWAR',    'PWR'),
('Quetta',                 'QUETTA',      'QTA'),
('Multan Cantonment',      'MULTAN',      'MLT'),
('Faisalabad',             'FAISALABAD',  'LYP'),
('Hyderabad',              'HYDERABAD',   'HYD'),
('Sukkur',                 'SUKKUR',      'SUK'),
('Bahawalpur',             'BAHAWALPUR',  'BWP');
GO

-- Verify
SELECT * FROM Stations;
GO

PRINT 'Stations added successfully! Now cities will show in dropdown.';