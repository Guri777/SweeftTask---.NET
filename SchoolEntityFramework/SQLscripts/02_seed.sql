INSERT INTO dbo.Teacher (FirstName, LastName, Gender, Subject)
VALUES (N'ანა', N'გოგოლაძე', 'F', N'მათემატიკა'),
       (N'ლაშა', N'ქავთარაძე', 'M', N'ფიზიკა'),
       (N'ნათია', N'კვესელავა', 'F', N'ქიმია');

INSERT INTO dbo.Pupil (FirstName, LastName, Gender, [Class])
VALUES (N'გიორგი', N'ბერიძე', 'M', N'10A'),
       (N'ნინო',   N'ტოგონიძე', 'F', N'10A'),
       (N'ლუკა',   N'ჭანტურია', 'M', N'9B');


INSERT INTO dbo.TeacherPupil (TeacherId, PupilId)
SELECT t.Id, p.Id FROM dbo.Teacher t CROSS JOIN dbo.Pupil p
WHERE (t.FirstName=N'ანა'   AND p.FirstName IN (N'გიორგი', N'ნინო'))
   OR (t.FirstName=N'ლაშა'  AND p.FirstName =  N'გიორგი')
   OR (t.FirstName=N'ნათია' AND p.FirstName =  N'ლუკა');
