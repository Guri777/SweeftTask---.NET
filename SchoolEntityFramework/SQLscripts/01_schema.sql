
IF OBJECT_ID('dbo.TeacherPupil','U') IS NOT NULL DROP TABLE dbo.TeacherPupil;
IF OBJECT_ID('dbo.Pupil','U')       IS NOT NULL DROP TABLE dbo.Pupil;
IF OBJECT_ID('dbo.Teacher','U')     IS NOT NULL DROP TABLE dbo.Teacher;
GO


CREATE TABLE dbo.Teacher (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    FirstName  NVARCHAR(50)  NOT NULL,
    LastName   NVARCHAR(50)  NOT NULL,
    Gender     CHAR(1)       NOT NULL CHECK (Gender IN ('M','F')),
    Subject    NVARCHAR(100) NOT NULL
);


CREATE TABLE dbo.Pupil (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    FirstName  NVARCHAR(50) NOT NULL,
    LastName   NVARCHAR(50) NOT NULL,
    Gender     CHAR(1)      NOT NULL CHECK (Gender IN ('M','F')),
    [Class]    NVARCHAR(20) NOT NULL
);


CREATE TABLE dbo.TeacherPupil (
    TeacherId INT NOT NULL,
    PupilId   INT NOT NULL,
    CONSTRAINT PK_TeacherPupil PRIMARY KEY (TeacherId, PupilId),
    CONSTRAINT FK_TP_Teacher FOREIGN KEY (TeacherId) REFERENCES dbo.Teacher(Id) ON DELETE CASCADE,
    CONSTRAINT FK_TP_Pupil   FOREIGN KEY (PupilId)   REFERENCES dbo.Pupil(Id)   ON DELETE CASCADE
);


CREATE INDEX IX_TeacherPupil_PupilId ON dbo.TeacherPupil(PupilId);
GO
