// DegreesList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class DegreesList : List<Degree>
    {
        public DegreesList() { }
        public DegreesList(IEnumerable<Degree> list) : base(list) { }
        public DegreesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Degree>().ToList()) { }

        // מיון תארים לפי שם
        public DegreesList OrderByName()
        {
            return new DegreesList(this.OrderBy(d => d.DegreeName));
        }
    }
}
