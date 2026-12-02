// SemestersList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class SemestersList : List<Semester>
    {
        public SemestersList() { }
        public SemestersList(IEnumerable<Semester> list) : base(list) { }
        public SemestersList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Semester>().ToList()) { }

        // מיון סמסטרים לפי מזהה
        public SemestersList OrderById()
        {
            return new SemestersList(this.OrderBy(s => s.Id));
        }
    }
}
