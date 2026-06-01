USE GymCareDB;



CREATE TABLE User_Health_Details (
    DetailID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    WeightKg DECIMAL(5, 2) NOT NULL,
    HeightCm DECIMAL(5, 2) NOT NULL,
    ActivityLevel VARCHAR(50) NOT NULL,
    Gender VARCHAR(20) NOT NULL,
);