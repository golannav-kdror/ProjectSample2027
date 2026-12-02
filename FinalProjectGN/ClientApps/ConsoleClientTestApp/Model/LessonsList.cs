// LessonsList.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class LessonsList : List<Lesson>
    {
        public LessonsList() { }
        public LessonsList(IEnumerable<Lesson> list) : base(list) { }
        public LessonsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Lesson>().ToList()) { }

        // מיון שיעורים לפי ציון מהגבוה לנמוך (ציונים שטרם הוזנו יופיעו בסוף)
        public LessonsList OrderByGradeDescending()
        {
            return new LessonsList(this.OrderByDescending(l => l.Grade ?? -1));
        }

        // סינון שיעורים של סטודנט ספציפי לפי מזהה
        public LessonsList FilterByStudentId(int studentId)
        {
            return new LessonsList(this.Where(l => l.Student != null && l.Student.Id == studentId));
        }

        // סינון שיעורים של מרצה ספציפי לפי מזהה
        public LessonsList FilterByTeacherId(int teacherId)
        {
            return new LessonsList(this.Where(l => l.Teacher != null && l.Teacher.Id == teacherId));
        }

        // סינון שיעורים לפי קורס וסמסטר
        public LessonsList FilterByCourseAndSemester(int courseId, int semesterInAYearId)
        {
            return new LessonsList(this.Where(l =>
                l.Course != null && l.Course.Id == courseId &&
                l.SemesterInAYear != null && l.SemesterInAYear.Id == semesterInAYearId));
        }

        // סינון קורסים בהם הסטודנט עבר בהצלחה
        public LessonsList FilterPassedLessons()
        {
            return new LessonsList(this.Where(l => l.IsPassed));
        }

        // הוספת פקטור של 5 נקודות לכל השיעורים ברשימה (Action<Lesson>)
        public void GiveBonus(int points)
        {
            this.ForEach(lesson =>
            {
                if (lesson.Grade.HasValue)
                    lesson.Grade = Math.Min(100, lesson.Grade.Value + points);
            });
        }

    }
}
