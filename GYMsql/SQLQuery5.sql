USE GymCareDB;
GO
DROP TABLE userDetails;

CREATE TABLE userDetails(
id INT PRIMARY KEY,--Removed IDENTITY(1,1)
weight FLOAT NOT NULL,
height FLOAT NOT NULL,
Work_hours INT NOT NULL,
FOREIGN KEY (id) REFERENCES Register(id)
);