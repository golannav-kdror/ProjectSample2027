// RolesList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class RolesList : List<Role>
    {
        public RolesList() { }
        public RolesList(IEnumerable<Role> list) : base(list) { }
        public RolesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Role>().ToList()) { }

        // מיון תפקידים לפי שם
        public RolesList OrderByName()
        {
            return new RolesList(this.OrderBy(r => r.RoleName));
        }
    }
}
