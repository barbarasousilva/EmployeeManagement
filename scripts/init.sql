CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

CREATE TABLE IF NOT EXISTS Employees (
    Id UUID PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(254) NOT NULL UNIQUE,
    DocNumber VARCHAR(11) NOT NULL UNIQUE,
    BirthDate TIMESTAMP NOT NULL,
    Role INT NOT NULL,
    PasswordHash TEXT NOT NULL,
    ManagerId UUID NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
    CONSTRAINT FK_Manager FOREIGN KEY (ManagerId) REFERENCES Employees(Id)
);

CREATE TABLE IF NOT EXISTS EmployeePhones (
    Id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    EmployeeId UUID NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL,
    
    CONSTRAINT FK_Employee_Phone FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
);

CREATE INDEX IX_Employees_Email ON Employees(Email);
CREATE INDEX IX_Employees_DocNumber ON Employees(DocNumber);