Setup:
--------------
- Run SQL script on database:

	CREATE DATABASE Parking;
	GO

	USE Parking;
	GO

	CREATE TABLE ParkingSpaces (
		Id INT IDENTITY(1,1) PRIMARY KEY,
		SpaceNumber INT NOT NULL,
		VehicleReg NVARCHAR(20) NULL,
		VehicleType INT NULL,
		TimeIn DATETIME NULL
	);
	GO

	INSERT INTO ParkingSpaces (SpaceNumber)
	VALUES (1), (2), (3), (4), (5), (6)
	
- Add connection string to appsettings (TDSRecruitmentTask\CarParkApi\appsettings.Development.json)
- Run default "http" launch profile

Assumptions:
--------------
- The car park has only one entry point. No concurrent operations.
- The first available space is determined by the first unoccupied record retrieved from the database.
- The car park capacity is small enough that database indexes are not required for optimal performance.
- No authentication or authorization is required for API access.

Questions:
--------------
- Can we use decimal instead of double for VehicleCharge? The decimal type is more appropriate for monetary values due to its precision.
- Should vehicle registration numbers be validated?