// AcademicRanksList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AcademicRanksList : List<AcademicRank>
    {
        public AcademicRanksList() { }
        public AcademicRanksList(IEnumerable<AcademicRank> list) : base(list) { }
        public AcademicRanksList(IEnumerable<BaseEntity> list)
            : base(list.Cast<AcademicRank>().ToList()) { }

        // מיון דרגות אקדמיות לפי היררכיה (מזהה)
        public AcademicRanksList OrderByRankLevel()
        {
            return new AcademicRanksList(this.OrderBy(r => r.Id));
        }
    }
}
