// SemesterInAYear.cs
namespace Model
{
    /// <summary>
    /// מייצגת מופע של סמסטר בשנת לימודים ספציפית (טבלת SemesterInAYearTBL).
    /// תרגום מפתחות זרים ליחסי הכלה: מכילה אובייקט Semester ואובייקט AcademicYear.
    /// </summary>
    public class SemesterInAYear : BaseEntity
    {
        private Semester semester;
        private AcademicYear year;

        public Semester Semester
        {
            get { return semester; }
            set { semester = value; }
        }

        public AcademicYear Year
        {
            get { return year; }
            set { year = value; }
        }

        // שדה מחושב (אינו נשמר במסד הנתונים): תצוגה מלאה של הסמסטר והשנה
        public string FullSemesterDisplay
        {
            get
            {
                string semName = Semester != null ? Semester.SemesterName : "";
                string yrName = Year != null ? Year.AcademicYearName : "";
                return $"{semName} ({yrName})".Trim();
            }
        }

        public SemesterInAYear() { }
    }
}
