// SemesterInAYearsList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class SemesterInAYearsList : List<SemesterInAYear>
    {
        public SemesterInAYearsList() { }
        public SemesterInAYearsList(IEnumerable<SemesterInAYear> list) : base(list) { }
        public SemesterInAYearsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<SemesterInAYear>().ToList()) { }

        // סינון כל הסמסטרים השייכים לשנת לימודים מסוימת
        public SemesterInAYearsList FilterByYearId(int yearId)
        {
            return new SemesterInAYearsList(this.Where(s => s.Year != null && s.Year.Id == yearId));
        }

        // מיון לפי שנת לימודים ולאחר מכן לפי מזהה סמסטר
        public SemesterInAYearsList OrderByYearAndSemester()
        {
            return new SemesterInAYearsList(
                this.OrderBy(s => s.Year?.AcademicYearName)
                    .ThenBy(s => s.Semester?.Id));
        }
    }
}
