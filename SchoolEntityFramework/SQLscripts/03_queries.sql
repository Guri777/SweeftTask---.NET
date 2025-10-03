
SELECT DISTINCT t.*
FROM dbo.Teacher AS t
JOIN dbo.TeacherPupil AS tp ON tp.TeacherId = t.Id
JOIN dbo.Pupil AS p        ON p.Id = tp.PupilId
WHERE p.FirstName = N'გიორგი';
