CREATE TABLE Teacher (
    TeacherId INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Subject NVARCHAR(50) NOT NULL
);

CREATE TABLE Pupil (
    PupilId INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Class NVARCHAR(20) NOT NULL
);

CREATE TABLE TeacherPupil (
    TeacherId INT NOT NULL,
    PupilId INT NOT NULL,
    PRIMARY KEY (TeacherId, PupilId), 
    FOREIGN KEY (TeacherId) REFERENCES Teacher(TeacherId) ON DELETE CASCADE,
    FOREIGN KEY (PupilId) REFERENCES Pupil(PupilId) ON DELETE CASCADE
);



SELECT DISTINCT t.TeacherId, t.FirstName, t.LastName, t.Subject FROM Teacher t
JOIN TeacherPupil tp ON t.TeacherId = tp.TeacherId
JOIN Pupil p ON tp.PupilId = p.PupilId
WHERE p.FirstName = N'გიორგი';