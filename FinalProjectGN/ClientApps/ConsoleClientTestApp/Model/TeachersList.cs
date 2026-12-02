// TeachersList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TeachersList : List<Teacher>
    {
        public TeachersList() { }
        public TeachersList(IEnumerable<Teacher> list) : base(list) { }
        public TeachersList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Teacher>().ToList()) { }

        // מיון מרצים לפי ותק (מהוותיק לחדש)
        public TeachersList OrderBySeniorityDescending()
        {
            return new TeachersList(this.OrderByDescending(t => t.SeniorityYears));
        }

        // סינון מרצים לפי דרגה אקדמית
        public TeachersList FilterByRank(int rankId)
        {
            return new TeachersList(this.Where(t => t.AcademicRank != null && t.AcademicRank.Id == rankId));
        }
    }
}
