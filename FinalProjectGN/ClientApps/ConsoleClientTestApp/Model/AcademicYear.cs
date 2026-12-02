// AcademicYear.cs
namespace Model
{
    /// <summary>
    /// מייצגת שנת לימודים אקדמית מתוך טבלת AcademicYearTBL
    /// </summary>
    public class AcademicYear : BaseEntity
    {
        private string academicYearName;

        public string AcademicYearName
        {
            get { return academicYearName; }
            set { academicYearName = value; }
        }

        public AcademicYear() { }
    }
}
