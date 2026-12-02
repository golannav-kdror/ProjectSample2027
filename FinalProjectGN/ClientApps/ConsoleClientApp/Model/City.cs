// City.cs
namespace Model
{
    /// <summary>
    /// מייצגת עיר מתוך טבלת CityTBL
    /// </summary>
    public class City : BaseEntity
    {
        private string cityName;

        public string CityName
        {
            get { return cityName; }
            set { cityName = value; }
        }

        public City() { }
    }
}
