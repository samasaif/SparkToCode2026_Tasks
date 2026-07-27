/* ====================================
   PART 1 - DATABASE & TABLE CREATION
   Part 2 — Referential Integrity & Constraints
  ====================================*/

-- Database creation script --
CREATE DATABASE CompanyDB;
GO
USE CompanyDB;
GO

-- Employee --
CREATE TABLE Employee(
                         Ssn CHAR(9) PRIMARY KEY,
                         Fname VARCHAR(30) NOT NULL,
                         Minit CHAR(1),
                         Lname VARCHAR(30) NOT NULL,
                         Address VARCHAR(100),
                         Sex CHAR(1) CHECK (Sex IN ('M','F')),
                         Bdate DATE,
                         Salary DECIMAL(10,2) CHECK (Salary > 0),
                         Dno INT NOT NULL,
                         Super_ssn CHAR(9),
                         FOREIGN KEY (Dno) REFERENCES Department(Dnumber),
                         FOREIGN KEY (Super_ssn) REFERENCES Employee(Ssn)
);
GO

-- Department --
CREATE TABLE Department(
                           Dnumber INT PRIMARY KEY,
                           Dname VARCHAR(50) NOT NULL UNIQUE,
                           NumberOfEmployees INT DEFAULT 0
);
GO

-- Add Department Manager --
ALTER TABLE Department
    ADD Mgr_ssn CHAR(9), Mgr_start_date DATE;
GO

ALTER TABLE Department
    ADD CONSTRAINT FK_Department_Manager FOREIGN KEY (Mgr_ssn) REFERENCES Employee(Ssn);
GO

-- Locations --
CREATE TABLE Dept_Locations(
                               Dnumber INT,
                               Dlocation VARCHAR(50),
                               PRIMARY KEY (Dnumber,Dlocation),
                               FOREIGN KEY (Dnumber) REFERENCES Department(Dnumber)
);
GO

-- Project --
CREATE TABLE Project(
                        Pnumber INT PRIMARY KEY,
                        Pname VARCHAR(50) NOT NULL,
                        Plocation VARCHAR(50),
                        Dnum INT NOT NULL,
                        FOREIGN KEY (Dnum) REFERENCES Department(Dnumber)
);
GO

-- Works_On --
CREATE TABLE Works_On(
                         Essn CHAR(9),
                         Pno INT,
                         Hours DECIMAL(4,1) CHECK (Hours > 0),
                         PRIMARY KEY(Essn,Pno),
                         FOREIGN KEY(Essn) REFERENCES Employee(Ssn),
                         FOREIGN KEY(Pno) REFERENCES Project(Pnumber)
);
GO

-- Dependent --
CREATE TABLE Dependent(
                          Essn CHAR(9),
                          Dependent_name VARCHAR(30),
                          Sex CHAR(1) CHECK (Sex IN ('M','F')),
                          Bdate DATE,
                          Relationship VARCHAR(20),
                          PRIMARY KEY(Essn,Dependent_name),
                          FOREIGN KEY(Essn) REFERENCES Employee(Ssn)
);
GO

/* ====================================
   Part 3 — CRUD Operations
  ====================================*/

-- 5 INSERT statements --

-- Insert departments first without assigning a manager.
-- This avoids the circular foreign key dependency:
-- Department requires a manager (Employee), while Employee must belong to a Department.
-- The manager will be assigned later using an UPDATE statement.

INSERT INTO Department (Dnumber, Dname)
VALUES
    (1, 'Headquarters'),
    (2, 'IT');

--Employee
INSERT INTO Employee
(Ssn, Fname, Minit, Lname, Bdate, Address, Sex, Salary, Super_ssn, Dno)
VALUES
    ('111111111', 'Sama', 'S', 'Saif', '2004-05-12', 'Muscat', 'F', 55000, NULL, 1),

    ('222222222', 'Basim', 'A', 'Ali', '1995-10-10', 'Sohar', 'M', 40000, '111111111', 1),

    ('333333333', 'Meera', 'K', 'Ahmed', '1998-02-01', 'Nizwa', 'F', 35000, '222222222', 2);

--Assign department managers
UPDATE Department
SET
    Mgr_ssn = '111111111',
    Mgr_start_date = '2025-01-01'
WHERE Dnumber = 1;

UPDATE Department
SET
    Mgr_ssn = '333333333',
    Mgr_start_date = '2025-01-10'
WHERE Dnumber = 2;

--Department locations
INSERT INTO Dept_Locations
VALUES
    (1, 'Muscat'),
    (1, 'Salalah'),
    (2, 'Sohar');

--Projects
INSERT INTO Project
(Pnumber, Pname, Plocation, Dnum)
VALUES
    (1, 'Website', 'Muscat', 1),
    (2, 'Mobile App', 'Sohar', 2);

--Works_On
INSERT INTO Works_On
(Essn, Pno, Hours)
VALUES
    ('222222222', 1, 20),
    ('333333333', 2, 35);

--Dependent
INSERT INTO Dependent
(Essn, Dependent_name, Sex, Bdate, Relationship)
VALUES
    ('333333333', 'Mahmood', 'M', '2015-05-05', 'Son');


-- 5 UPDATE statements --
-- 1. Give Sama a raise
UPDATE Employee
SET Salary = Salary + 5000
WHERE Ssn = '111111111';

-- 2. Move Meera to Department 1
UPDATE Employee
SET Dno = 1
WHERE Ssn = '333333333';

-- 3. Change project location
UPDATE Project
SET Plocation = 'Nizwa'
WHERE Pnumber = 2;

-- 4. Update hours worked
UPDATE Works_On
SET Hours = 30
WHERE Essn = '222222222' AND Pno = 1;

-- 5. Correct dependent relationship
UPDATE Dependent
SET Relationship = 'Child'
WHERE Essn = '333333333'
  AND Dependent_name = 'Mahmood';

-- 2 DELETE statements -- 

-- DELETE 1
-- Delete child records first because ON DELETE CASCADE was not used.
DELETE FROM Dependent
WHERE Essn = '333333333';

DELETE FROM Works_On
WHERE Essn = '333333333';

-- DELETE 2
-- The employee is currently referenced as a department manager.
-- Remove that reference before deleting the employee to preserve referential integrity.

UPDATE Department
SET Mgr_ssn = NULL,
    Mgr_start_date = NULL
WHERE Mgr_ssn = '333333333';

DELETE FROM Employee
WHERE Ssn = '333333333';