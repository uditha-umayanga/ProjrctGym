USE GymCareDB;

CREATE TABLE feedback (
    FeedbackID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,                          
    TodayWeight DECIMAL(5,2) NULL,               
    WorkoutDifficulty VARCHAR(20) NULL,           
    IsTaskComplete BIT NULL,                  
    Comments NVARCHAR(MAX) NULL,                  
    SubmissionDate DATETIME DEFAULT GETDATE()
);
