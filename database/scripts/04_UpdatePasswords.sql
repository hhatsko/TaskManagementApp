-- Update passwords with BCrypt hashes
USE TaskManagementDB;
GO

-- Admin password: Admin123!
UPDATE Users 
SET PasswordHash = '$2a$11$.xgecnL6anfkq2fi52hguuNvM9.zjaKOpz72LhrfpEdCUjmQsbRPK'
WHERE Email = 'admin@taskapp.com';

-- User password: User123!
UPDATE Users 
SET PasswordHash = '$2a$11$FI12YiONgysh6di5OH7pYO78oMoXDAJjP4quYLBl3I1ySq05T4qpe'
WHERE Email = 'john.doe@example.com';

-- User password: User123!
UPDATE Users 
SET PasswordHash = '$2a$11$FI12YiONgysh6di5OH7pYO78oMoXDAJjP4quYLBl3I1ySq05T4qpe'
WHERE Email = 'jane.smith@example.com';
GO

SELECT Email, PasswordHash, FirstName, LastName, Role 
FROM Users;
GO
