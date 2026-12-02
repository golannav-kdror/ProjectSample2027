// Degree.cs
namespace Model
{
    /// <summary>
    /// מייצגת תואר אקדמי (B.Sc, M.A וכו') מתוך טבלת DegreeTBL
    /// </summary>
    public class Degree : BaseEntity
    {
        private string degreeName;

        public string DegreeName
        {
            get { return degreeName; }
            set { degreeName = value; }
        }

        public Degree() { }
    }
}
