use GymCareDB;
ALTER TABLE dbo.feedback
ADD CONSTRAINT FK_Feedback_UserDetails
FOREIGN KEY (UserID) REFERENCES dbo.User_Details(user_id);