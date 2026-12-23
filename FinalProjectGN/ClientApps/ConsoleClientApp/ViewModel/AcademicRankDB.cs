using System.Linq;
using Model;

namespace ViewModel
{
    public class AcademicRankDB : BaseDB
    {
        private static AcademicRanksList list = null;

        protected override BaseEntity NewEntity()
        {
            return new AcademicRank();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            AcademicRank rank = entity as AcademicRank;
            rank.Id = (int)reader["Id"];
            rank.RankName = reader["RankName"].ToString();
            return rank;
        }

        public AcademicRanksList SelectAll()
        {
            command.CommandText = "SELECT * FROM AcademicRankTBL";
            list = new AcademicRanksList(base.Select());
            return list;
        }

        public static AcademicRank SelectById(int id)
        {
            if (list == null)
            {
                AcademicRankDB db = new AcademicRankDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(r => r.Id == id);
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            AcademicRank rank = entity as AcademicRank;
            return $"INSERT INTO AcademicRankTBL (RankName) VALUES (N'{rank.RankName}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            AcademicRank rank = entity as AcademicRank;
            return $"UPDATE AcademicRankTBL SET RankName = N'{rank.RankName}' WHERE Id = {rank.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            AcademicRank rank = entity as AcademicRank;
            return $"DELETE FROM AcademicRankTBL WHERE Id = {rank.Id}";
        }
    }
}
