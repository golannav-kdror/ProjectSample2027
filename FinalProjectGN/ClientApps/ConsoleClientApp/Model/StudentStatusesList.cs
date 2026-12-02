// StudentStatusesList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class StudentStatusesList : List<StudentStatus>
    {
        public StudentStatusesList() { }
        public StudentStatusesList(IEnumerable<StudentStatus> list) : base(list) { }
        public StudentStatusesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<StudentStatus>().ToList()) { }

        // מיון סטטוסים לפי מזהה
        public StudentStatusesList OrderById()
        {
            return new StudentStatusesList(this.OrderBy(s => s.Id));
        }
    }
}
