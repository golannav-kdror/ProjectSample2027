// Teacher.cs
using System;
using System.Linq;

namespace Model
{
    /// <summary>
    /// מייצגת מרצה בקמפוס (טבלת TeacherTBL).
    /// יורשת מ-Person, מכילה אובייקט עבור הדרגה האקדמית,
    /// וכן אוסף פנימי של השיעורים שהמרצה מלמד (יחס יחיד-רבים).
    /// </summary>
    public class Teacher : Person
    {
        private DateTime hireDate = DateTime.Today;
        private AcademicRank academicRank; // יחס הכלה במקום AcademicRankId
        private LessonsList lessonsList = new LessonsList(); // אוסף פנימי של שיעורי המרצה

        public DateTime HireDate
        {
            get { return hireDate; }
            set { hireDate = value; }
        }

        public AcademicRank AcademicRank
        {
            get { return academicRank; }
            set { academicRank = value; }
        }

        public LessonsList LessonsList
        {
            get { return lessonsList; }
            set { lessonsList = value ?? new LessonsList(); }
        }

        // --- שדות מחושבים (אינם נשמרים במסד הנתונים) ---

        // שדה מחושב: ותק העסקה בשנים
        public int SeniorityYears
        {
            get
            {
                int years = DateTime.Today.Year - HireDate.Year;
                if (HireDate.Date > DateTime.Today.AddYears(-years))
                {
                    years--;
                }
                return years < 0 ? 0 : years;
            }
        }

        // שדה מחושב: מספר הסטודנטים הייחודיים שהמרצה מלמד
        public int TotalUniqueStudents
        {
            get
            {
                if (LessonsList == null || LessonsList.Count == 0)
                    return 0;

                return LessonsList
                    .Where(l => l.Student != null)
                    .Select(l => l.Student.Id)
                    .Distinct()
                    .Count();
            }
        }

        // שדה מחושב: ממוצע הציונים שניתנו בשיעורי המרצה
        public double AverageGivenGrade
        {
            get
            {
                if (LessonsList == null || LessonsList.Count == 0)
                    return 0;

                var gradedLessons = LessonsList.Where(l => l.Grade.HasValue).ToList();
                if (gradedLessons.Count == 0)
                    return 0;

                return Math.Round(gradedLessons.Average(l => l.Grade.Value), 2);
            }
        }

        public Teacher() { }
    }
}
