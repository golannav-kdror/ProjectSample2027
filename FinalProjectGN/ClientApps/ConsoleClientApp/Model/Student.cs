// Student.cs
using System;
using System.Linq;

namespace Model
{
    /// <summary>
    /// מייצגת סטודנט בקמפוס (טבלת StudentTBL).
    /// יורשת מ-Person, מכילה אובייקטים עבור התואר והסטטוס האקדמי,
    /// וכן אוסף פנימי של השיעורים בהם הסטודנט רשום (יחס יחיד-רבים).
    /// </summary>
    public class Student : Person
    {
        private Degree learnToDegree;        // יחס הכלה במקום LearnToDegreeId
        private StudentStatus studentStatus; // יחס הכלה במקום StudentStatusId
        private DateTime registrationDate = DateTime.Today;
        private LessonsList lessonsList = new LessonsList(); // אוסף פנימי של שיעורי הסטודנט

        public Degree LearnToDegree
        {
            get { return learnToDegree; }
            set { learnToDegree = value; }
        }

        public StudentStatus StudentStatus
        {
            get { return studentStatus; }
            set { studentStatus = value; }
        }

        public DateTime RegistrationDate
        {
            get { return registrationDate; }
            set { registrationDate = value; }
        }

        public LessonsList LessonsList
        {
            get { return lessonsList; }
            set { lessonsList = value ?? new LessonsList(); }
        }

        // --- שדות מחושבים (אינם נשמרים במסד הנתונים) ---

        // שדה מחושב: ותק לימודים בשנים
        public int StudyYears
        {
            get
            {
                int years = DateTime.Today.Year - RegistrationDate.Year;
                if (RegistrationDate.Date > DateTime.Today.AddYears(-years))
                {
                    years--;
                }
                return years < 0 ? 0 : years;
            }
        }

        // שדה מחושב: רשימת השיעורים/קורסים שהסטודנט סיים בהצלחה (ציון עובר)
        public LessonsList FinishedCourses
        {
            get
            {
                if (LessonsList == null || LessonsList.Count == 0)
                    return new LessonsList();
                return new LessonsList(LessonsList.Where(lesson => lesson.IsPassed));
            }
        }

        // שדה מחושב: סך נקודות הזכות שנצברו בקורסים שעברו בהצלחה
        public int TotalCredits
        {
            get
            {
                return FinishedCourses
                    .Where(l => l.Course != null)
                    .Sum(l => l.Course.Credits);
            }
        }

        // שדה מחושב: ממוצע ציונים משוקלל (לפי נקודות זכות) עבור שיעורים עם ציון
        public double WeightedAverage
        {
            get
            {
                if (LessonsList == null || LessonsList.Count == 0)
                    return 0;

                var gradedLessons = LessonsList
                    .Where(l => l.Grade.HasValue && l.Course != null && l.Course.Credits > 0)
                    .ToList();

                if (gradedLessons.Count == 0)
                    return 0;

                double totalWeightedScore = gradedLessons.Sum(l => l.Grade.Value * l.Course.Credits);
                int totalWeight = gradedLessons.Sum(l => l.Course.Credits);

                return totalWeight > 0 ? Math.Round(totalWeightedScore / totalWeight, 2) : 0;
            }
        }

        // שדה מחושב: ממוצע ציונים אריתמטי רגיל עבור שיעורים עם ציון
        public double SimpleAverage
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

        public Student() { }
    }
}
