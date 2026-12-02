using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AdminsList : List<Admin>
    {
        public AdminsList() { }
        public AdminsList(IEnumerable<Admin> list) : base(list) { }
        public AdminsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Admin>().ToList()) { }

        // מיון מנהלים לפי שם מלא בסדר עולה
        public AdminsList OrderByFullName()
        {
            return new AdminsList(this.OrderBy(a => a.FullName));
        }

        // סינון מנהלים לפי מחלקה/תחום ניהול
        public AdminsList FilterByDepartment(string department)
        {
            return new AdminsList(this.Where(a => a.Department != null && a.Department.Contains(department)));
        }
    }
}
