// CoursesList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CoursesList : List<Course>
    {
        public CoursesList() { }
        public CoursesList(IEnumerable<Course> list) : base(list) { }
        public CoursesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Course>().ToList()) { }

        // מיון קורסים לפי נקודות זכות מהגבוה לנמוך
        public CoursesList OrderByCreditsDescending()
        {
            return new CoursesList(this.OrderByDescending(c => c.Credits));
        }

        // סינון קורסים בעלי מינימום נקודות זכות
        public CoursesList FilterByMinCredits(int minCredits)
        {
            return new CoursesList(this.Where(c => c.Credits >= minCredits));
        }
    }
}
