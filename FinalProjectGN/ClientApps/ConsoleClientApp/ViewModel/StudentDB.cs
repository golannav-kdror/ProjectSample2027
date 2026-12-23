using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class StudentDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Student();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Student student = entity as Student;
            base.CreateModel(student);

            int degreeId = (int)reader["LearnToDegreeId"];
            student.LearnToDegree = DegreeDB.SelectById(degreeId);

            int statusId = (int)reader["StudentStatusId"];
            student.StudentStatus = StudentStatusDB.SelectById(statusId);

            student.RegistrationDate = (DateTime)reader["RegistrationDate"];
            return student;
        }

        public StudentsList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id)";
            return new StudentsList(base.Select());
        }

        public StudentsList SelectByName(string firstName, string lastName)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
                                  $"WHERE FirstName = N'{firstName}' AND LastName = N'{lastName}'";
            return new StudentsList(base.Select());
        }

        public Student SelectById(int id)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
                                  $"WHERE PersonTBL.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Student : null;
        }

        public void LoadLessons(Student student)
        {
            if (student == null) return;
            LessonDB lessonDB = new LessonDB();
            student.LessonsList = lessonDB.SelectByStudentId(student.Id);
        }

        public override void Insert(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                base.Insert(student);
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, student));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                base.Update(student);
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, student));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, student));
                base.Delete(student);
            }
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Student s = entity as Student;
            return $"INSERT INTO StudentTBL (Id, LearnToDegreeId, StudentStatusId, RegistrationDate) " +
                   $"VALUES ({s.Id}, {s.LearnToDegree.Id}, {s.StudentStatus.Id}, '{s.RegistrationDate:yyyy-MM-dd}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Student s = entity as Student;
            return $"UPDATE StudentTBL SET LearnToDegreeId = {s.LearnToDegree.Id}, " +
                   $"StudentStatusId = {s.StudentStatus.Id}, RegistrationDate = '{s.RegistrationDate:yyyy-MM-dd}' " +
                   $"WHERE Id = {s.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Student s = entity as Student;
            return $"DELETE FROM StudentTBL WHERE Id = {s.Id}";
        }
    }
}
