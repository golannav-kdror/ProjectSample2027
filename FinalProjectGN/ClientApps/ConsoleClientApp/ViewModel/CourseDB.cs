using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class CourseDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Course();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Course course = entity as Course;
            course.Id = (int)reader["Id"];
            course.CourseName = reader["CourseName"].ToString();
            course.Description = reader["Description"].ToString();
            course.Credits = (int)reader["Credits"];
            return course;
        }

        public CoursesList SelectAll()
        {
            command.CommandText = "SELECT * FROM CourseTBL";
            return new CoursesList(base.Select());
        }

        public Course SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM CourseTBL WHERE Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Course : null;
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Course c = entity as Course;
            return $"INSERT INTO CourseTBL (CourseName, Description, Credits) " +
                   $"VALUES (N'{c.CourseName}', N'{c.Description}', {c.Credits})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Course c = entity as Course;
            return $"UPDATE CourseTBL SET CourseName = N'{c.CourseName}', Description = N'{c.Description}', " +
                   $"Credits = {c.Credits} WHERE Id = {c.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Course c = entity as Course;
            return $"DELETE FROM CourseTBL WHERE Id = {c.Id}";
        }
    }
}
