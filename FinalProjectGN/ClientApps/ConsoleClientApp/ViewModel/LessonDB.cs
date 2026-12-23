using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class LessonDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Lesson();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Lesson lesson = entity as Lesson;
            lesson.Id = (int)reader["Id"];

            int studentId = (int)reader["StudentId"];
            lesson.Student = new StudentDB().SelectById(studentId);

            int teacherId = (int)reader["TeacherId"];
            lesson.Teacher = new TeacherDB().SelectById(teacherId);

            int courseId = (int)reader["CourseId"];
            lesson.Course = new CourseDB().SelectById(courseId);

            lesson.Grade = reader["Grade"] != DBNull.Value ? (int?)Convert.ToInt32(reader["Grade"]) : null;

            int siyId = (int)reader["SemesterInAYearId"];
            lesson.SemesterInAYear = SemesterInAYearDB.SelectById(siyId);

            return lesson;
        }

        public LessonsList SelectAll()
        {
            command.CommandText = "SELECT * FROM LessonTBL";
            return new LessonsList(base.Select());
        }

        public LessonsList SelectByStudentId(int studentId)
        {
            command.CommandText = $"SELECT * FROM LessonTBL WHERE StudentId = {studentId}";
            return new LessonsList(base.Select());
        }

        public LessonsList SelectByTeacherId(int teacherId)
        {
            command.CommandText = $"SELECT * FROM LessonTBL WHERE TeacherId = {teacherId}";
            return new LessonsList(base.Select());
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Lesson l = entity as Lesson;
            string gradeVal = l.Grade.HasValue ? l.Grade.Value.ToString() : "NULL";
            return $"INSERT INTO LessonTBL (StudentId, TeacherId, CourseId, Grade, SemesterInAYearId) " +
                   $"VALUES ({l.Student.Id}, {l.Teacher.Id}, {l.Course.Id}, {gradeVal}, {l.SemesterInAYear.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Lesson l = entity as Lesson;
            string gradeVal = l.Grade.HasValue ? l.Grade.Value.ToString() : "NULL";
            return $"UPDATE LessonTBL SET StudentId = {l.Student.Id}, TeacherId = {l.Teacher.Id}, " +
                   $"CourseId = {l.Course.Id}, Grade = {gradeVal}, SemesterInAYearId = {l.SemesterInAYear.Id} " +
                   $"WHERE Id = {l.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Lesson l = entity as Lesson;
            return $"DELETE FROM LessonTBL WHERE Id = {l.Id}";
        }
    }
}
