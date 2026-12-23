using System.Linq;
using Model;

namespace ViewModel
{
    public class SemesterDB : BaseDB
    {
        private static SemestersList list = null;

        protected override BaseEntity NewEntity()
        {
            return new Semester();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Semester semester = entity as Semester;
            semester.Id = (int)reader["Id"];
            semester.SemesterName = reader["SemesterName"].ToString();
            return semester;
        }

        public SemestersList SelectAll()
        {
            command.CommandText = "SELECT * FROM SemesterTBL";
            list = new SemestersList(base.Select());
            return list;
        }

        public static Semester SelectById(int id)
        {
            if (list == null)
            {
                SemesterDB db = new SemesterDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Semester semester = entity as Semester;
            return $"INSERT INTO SemesterTBL (SemesterName) VALUES (N'{semester.SemesterName}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Semester semester = entity as Semester;
            return $"UPDATE SemesterTBL SET SemesterName = N'{semester.SemesterName}' WHERE Id = {semester.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Semester semester = entity as Semester;
            return $"DELETE FROM SemesterTBL WHERE Id = {semester.Id}";
        }
    }
}
