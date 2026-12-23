using System.Collections.Generic;
using System.Linq;
using Model;

namespace ViewModel
{
    public class CityDB : BaseDB
    {
        private static CitiesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new City();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            City city = entity as City;
            city.Id = (int)reader["Id"];
            city.CityName = reader["CityName"].ToString();
            return city;
        }

        public CitiesList SelectAll()
        {
            command.CommandText = "SELECT * FROM CityTBL";
            list = new CitiesList(base.Select());
            return list;
        }

        public static City SelectById(int id)
        {
            if (list == null)
            {
                CityDB db = new CityDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(c => c.Id == id);
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            City city = entity as City;
            return $"INSERT INTO CityTBL (CityName) VALUES (N'{city.CityName}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            City city = entity as City;
            return $"UPDATE CityTBL SET CityName = N'{city.CityName}' WHERE Id = {city.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            City city = entity as City;
            return $"DELETE FROM CityTBL WHERE Id = {city.Id}";
        }
    }
}
