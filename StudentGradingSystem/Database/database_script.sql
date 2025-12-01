-- Sukuriame duomenų bazę
CREATE DATABASE IF NOT EXISTS AkademineIS;
USE AkademineIS;

-- Lentelė naudotojams (administratorius, dėstytojas, studentas)
CREATE TABLE IF NOT EXISTS Naudotojai (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Vardas VARCHAR(50) NOT NULL,
    Pavarde VARCHAR(50) NOT NULL,
    Slaptazodis VARCHAR(100) NOT NULL,
    Role ENUM('Administratorius', 'Destytojas', 'Studentas') NOT NULL
);

-- Lentelė studentų grupėms
CREATE TABLE IF NOT EXISTS Grupes (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Pavadinimas VARCHAR(50) NOT NULL
);

-- Lentelė dalykams
CREATE TABLE IF NOT EXISTS Dalykai (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Pavadinimas VARCHAR(100) NOT NULL
);

-- Lentelė studentų pažymiams
CREATE TABLE IF NOT EXISTS Pazymiai (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    StudentasId INT NOT NULL,
    DalykasId INT NOT NULL,
    Pazymys INT NOT NULL,
    FOREIGN KEY (StudentasId) REFERENCES Naudotojai(Id),
    FOREIGN KEY (DalykasId) REFERENCES Dalykai(Id)
);

-- Pradiniai duomenys
INSERT INTO Naudotojai (Vardas, Pavarde, Slaptazodis, Role)
VALUES
('admin', 'admin', 'admin', 'Administratorius'),
('jonas', 'jonaitis', '1234', 'Destytojas'),
('petras', 'petraitis', 'abcd', 'Studentas');
