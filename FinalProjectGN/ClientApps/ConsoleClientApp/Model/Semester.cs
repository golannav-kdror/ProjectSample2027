// Semester.cs
namespace Model
{
    /// <summary>
    /// מייצגת סוג סמסטר (סתיו, חורף, קיץ) מתוך טבלת SemesterTBL
    /// </summary>
    public class Semester : BaseEntity
    {
        private string semesterName;

        public string SemesterName
        {
            get { return semesterName; }
            set { semesterName = value; }
        }

        public Semester() { }
    }
}
