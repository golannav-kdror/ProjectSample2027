using System.Linq;
using Model;

namespace ViewModel
{
    public class SemesterInAYearDB : BaseDB
    {
        private static SemesterInAYearsList list = null;

        protected override BaseEntity NewEntity()
        {
            return new SemesterInAYear();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            SemesterInAYear siy = entity as SemesterInAYear;
            siy.Id = (int)reader["Id"];
            int yearId = (int)reader["YearId"];
            siy.Year = AcademicYearDB.SelectById(yearId);
            int semesterId = (int)reader["SemesterId"];
            siy.Semester = SemesterDB.SelectById(semesterId);
            return siy;
        }

        public SemesterInAYearsList SelectAll()
        {
            command.CommandText = "SELECT * FROM SemesterInAYearTBL";
            list = new SemesterInAYearsList(base.Select());
            return list;
        }

        public static SemesterInAYear SelectById(int id)
        {
            if (list == null)
            {
                SemesterInAYearDB db = new SemesterInAYearDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            SemesterInAYear siy = entity as SemesterInAYear;
            return $"INSERT INTO SemesterInAYearTBL (YearId, SemesterId) VALUES ({siy.Year.Id}, {siy.Semester.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            SemesterInAYear siy = entity as SemesterInAYear;
            return $"UPDATE SemesterInAYearTBL SET YearId = {siy.Year.Id}, SemesterId = {siy.Semester.Id} WHERE Id = {siy.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            SemesterInAYear siy = entity as SemesterInAYear;
            return $"DELETE FROM SemesterInAYearTBL WHERE Id = {siy.Id}";
        }
    }
}
