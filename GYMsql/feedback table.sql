USE GymCareDB;




CREATE TABLE gym_feedback (
    feedback_id INT IDENTITY(1,1) PRIMARY KEY, 
    username VARCHAR(100) NOT NULL,
    feedback_date DATE NOT NULL,
    today_weight DECIMAL(5,2),
    today_height DECIMAL(5,2),
    workout_difficulty VARCHAR(20),            
    is_task_complete BIT,                       
    additional_comments TEXT,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP 
);