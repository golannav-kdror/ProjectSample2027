using System.Linq;
using Model;

namespace ViewModel
{
    public class AcademicYearDB : BaseDB
    {
        private static AcademicYearsList list = null;

        protected override BaseEntity NewEntity()
        {
            return new AcademicYear();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            AcademicYear year = entity as AcademicYear;
            year.Id = (int)reader["Id"];
            year.AcademicYearName = reader["AcademicYear"].ToString();
            return year;
        }

        public AcademicYearsList SelectAll()
        {
            command.CommandText = "SELECT * FROM AcademicYearTBL";
            list = new AcademicYearsList(base.Select());
            return list;
        }

        public static AcademicYear SelectById(int id)
        {
            if (list == null)
            {
                AcademicYearDB db = new AcademicYearDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(y => y.Id == id);
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            AcademicYear year = entity as AcademicYear;
            return $"INSERT INTO AcademicYearTBL (AcademicYear) VALUES (N'{year.AcademicYearName}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            AcademicYear year = entity as AcademicYear;
            return $"UPDATE AcademicYearTBL SET AcademicYear = N'{year.AcademicYearName}' WHERE Id = {year.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            AcademicYear year = entity as AcademicYear;
            return $"DELETE FROM AcademicYearTBL WHERE Id = {year.Id}";
        }
    }
}
