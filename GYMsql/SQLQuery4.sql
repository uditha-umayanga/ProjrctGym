USE GymCareDB;
GO
ALTER TABLE [userDetails]
ADD CONSTRAINT FK_userDetails_RegisterTable
FOREIGN KEY ([lid]) REFERENCES [Register]([lid]);