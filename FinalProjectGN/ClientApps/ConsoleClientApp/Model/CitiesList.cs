// CitiesList.cs
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CitiesList : List<City>
    {
        // 1. בנאי ריק
        public CitiesList() { }

        // 2. בנאי המקבל אוסף של City
        public CitiesList(IEnumerable<City> list) : base(list) { }

        // 3. בנאי הממיר אוסף כללי של BaseEntity לאוסף City
        public CitiesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<City>().ToList()) { }

        // מיון ערים לפי שם בסדר עולה (א-ב)
        public CitiesList OrderByName()
        {
            return new CitiesList(this.OrderBy(c => c.CityName));
        }

        // סינון ערים לפי מחרוזת חיפוש
        public CitiesList FilterByName(string text)
        {
            return new CitiesList(this.Where(c => c.CityName != null && c.CityName.Contains(text)));
        }
    }
}
