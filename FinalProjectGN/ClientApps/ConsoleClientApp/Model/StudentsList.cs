// StudentsList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class StudentsList : List<Student>
    {
        public StudentsList() { }
        public StudentsList(IEnumerable<Student> list) : base(list) { }
        public StudentsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Student>().ToList()) { }

        // מיון סטודנטים לפי שם מלא
        public StudentsList OrderByFullName()
        {
            return new StudentsList(this.OrderBy(s => s.FullName));
        }

        // סינון סטודנטים לפי עיר מגורים
        public StudentsList FilterByCity(int cityId)
        {
            return new StudentsList(this.Where(s => s.City != null && s.City.Id == cityId));
        }

        // סינון סטודנטים לפי סטטוס לימודים (למשל: מן המניין)
        public StudentsList FilterByStatus(int statusId)
        {
            return new StudentsList(this.Where(s => s.StudentStatus != null && s.StudentStatus.Id == statusId));
        }

        // סינון סטודנטים לפי תואר נלמד
        public StudentsList FilterByDegree(int degreeId)
        {
            return new StudentsList(this.Where(s => s.LearnToDegree != null && s.LearnToDegree.Id == degreeId));
        }
    }
}
