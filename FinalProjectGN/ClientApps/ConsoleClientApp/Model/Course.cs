// Course.cs
namespace Model
{
    /// <summary>
    /// מייצגת קורס אקדמי מתוך טבלת CourseTBL
    /// </summary>
    public class Course : BaseEntity
    {
        private string courseName;
        private string description;
        private int credits;

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public int Credits
        {
            get { return credits; }
            set { credits = value; }
        }

        public Course() { }
    }
}
