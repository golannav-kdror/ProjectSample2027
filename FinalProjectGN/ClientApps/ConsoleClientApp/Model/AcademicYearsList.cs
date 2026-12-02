// AcademicYearsList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AcademicYearsList : List<AcademicYear>
    {
        public AcademicYearsList() { }
        public AcademicYearsList(IEnumerable<AcademicYear> list) : base(list) { }
        public AcademicYearsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<AcademicYear>().ToList()) { }

        // מיון שנות לימוד מהחדשה לישנה
        public AcademicYearsList OrderByYearDescending()
        {
            return new AcademicYearsList(this.OrderByDescending(y => y.AcademicYearName));
        }
    }
}
