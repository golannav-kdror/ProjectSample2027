// Lesson.cs
namespace Model
{
    /// <summary>
    /// מייצגת רישום של סטודנט לקורס אצל מרצה בסמסטר מסוים (טבלת קישור LessonTBL).
    /// מתרגמת את ארבעת המפתחות הזרים לאובייקטים מלאים.
    /// </summary>
    public class Lesson : BaseEntity
    {
        private Student student;                 // יחס הכלה במקום StudentId
        private Teacher teacher;                 // יחס הכלה במקום TeacherId
        private Course course;                   // יחס הכלה במקום CourseId
        private int? grade;                      // Nullable int כי ב-SQL העמודה Grade מאפשרת NULL (טרם הוזן ציון)
        private SemesterInAYear semesterInAYear; // יחס הכלה במקום SemesterInAYearId

        public Student Student
        {
            get { return student; }
            set { student = value; }
        }

        public Teacher Teacher
        {
            get { return teacher; }
            set { teacher = value; }
        }

        public Course Course
        {
            get { return course; }
            set { course = value; }
        }

        public int? Grade
        {
            get { return grade; }
            set { grade = value; }
        }

        public SemesterInAYear SemesterInAYear
        {
            get { return semesterInAYear; }
            set { semesterInAYear = value; }
        }

        // --- שדות מחושבים (אינם נשמרים במסד הנתונים) ---

        // שדה מחושב: האם הסטודנט עבר את הקורס (ציון עובר 56 ומעלה)
        public bool IsPassed
        {
            get { return Grade.HasValue && Grade.Value >= 56; }
        }

        // שדה מחושב: תיאור מילולי של סטטוס הציון
        public string GradeStatus
        {
            get
            {
                if (!Grade.HasValue)
                    return "טרם הוזן ציון";
                return Grade.Value >= 56 ? "עבר" : "נכשל";
            }
        }

        public Lesson() { }
    }
}
