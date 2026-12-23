using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class TeacherDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Teacher();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            base.CreateModel(teacher);

            teacher.HireDate = (DateTime)reader["HireDate"];

            int rankId = (int)reader["AcademicRankId"];
            teacher.AcademicRank = AcademicRankDB.SelectById(rankId);

            return teacher;
        }

        public TeachersList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN TeacherTBL ON PersonTBL.Id = TeacherTBL.Id)";
            return new TeachersList(base.Select());
        }

        public Teacher SelectById(int id)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN TeacherTBL ON PersonTBL.Id = TeacherTBL.Id) " +
                                  $"WHERE PersonTBL.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Teacher : null;
        }

        public void LoadLessons(Teacher teacher)
        {
            if (teacher == null) return;
            LessonDB lessonDB = new LessonDB();
            teacher.LessonsList = lessonDB.SelectByTeacherId(teacher.Id);
        }

        public override void Insert(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                base.Insert(teacher);
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, teacher));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                base.Update(teacher);
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, teacher));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, teacher));
                base.Delete(teacher);
            }
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Teacher t = entity as Teacher;
            return $"INSERT INTO TeacherTBL (Id, HireDate, AcademicRankId) " +
                   $"VALUES ({t.Id}, '{t.HireDate:yyyy-MM-dd}', {t.AcademicRank.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Teacher t = entity as Teacher;
            return $"UPDATE TeacherTBL SET HireDate = '{t.HireDate:yyyy-MM-dd}', AcademicRankId = {t.AcademicRank.Id} " +
                   $"WHERE Id = {t.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Teacher t = entity as Teacher;
            return $"DELETE FROM TeacherTBL WHERE Id = {t.Id}";
        }
    }
}
