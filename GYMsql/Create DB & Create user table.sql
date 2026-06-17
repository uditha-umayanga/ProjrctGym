CREATE DATABASE GymCareDB;


CREATE TABLE User_Details (
    user_id INT IDENTITY(1,1) PRIMARY KEY,
    full_name VARCHAR(50) NOT NULL,
    email_address VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(50) NOT NULL
);