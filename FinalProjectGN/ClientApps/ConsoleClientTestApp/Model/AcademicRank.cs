// AcademicRank.cs
namespace Model
{
    /// <summary>
    /// מייצגת דרגה אקדמית של מרצה מתוך טבלת AcademicRankTBL
    /// </summary>
    public class AcademicRank : BaseEntity
    {
        private string rankName;

        public string RankName
        {
            get { return rankName; }
            set { rankName = value; }
        }

        public AcademicRank() { }
    }
}
