// Person.cs
using System;

namespace Model
{
    /// <summary>
    /// מחלקת בסיס אבסטרקטית לייצוג אדם בקמפוס (טבלת PersonTBL).
    /// יורשת מ-BaseEntity ומהווה מחלקת אב עבור Student ו-Teacher.
    /// </summary>
    public abstract class Person : BaseEntity
    {
        private string firstName;
        private string lastName;
        private City city; // יחס הכלה במקום המפתח הזר CityId
        private string phone;
        private DateTime birthday = new DateTime(2000, 1, 1);
        private DateTime createAt = DateTime.Now;
        private string photoFileName = "DefaultImg.png";
        private string street;
        private int houseNumber;
        private string zipCode;

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public City City
        {
            get { return city; }
            set { city = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public DateTime Birthday
        {
            get { return birthday; }
            set { birthday = value; }
        }

        public DateTime CreateAt
        {
            get { return createAt; }
            set { createAt = value; }
        }

        public string PhotoFileName
        {
            get { return photoFileName; }
            set { photoFileName = value; }
        }

        public string Street
        {
            get { return street; }
            set { street = value; }
        }

        public int HouseNumber
        {
            get { return houseNumber; }
            set { houseNumber = value; }
        }

        public string ZipCode
        {
            get { return zipCode; }
            set { zipCode = value; }
        }

        // --- שדות מחושבים (אינם קיימים כעמודות במסד הנתונים) ---

        // שדה מחושב: שם מלא של האדם
        public string FullName
        {
            get { return $"{FirstName} {LastName}".Trim(); }
        }

        // שדה מחושב: חישוב גיל מדויק לפי תאריך הלידה והתאריך הנוכחי
        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }

        // שדה מחושב: כתובת מגורים מלאה
        public string FullAddress
        {
            get
            {
                string cityStr = City != null ? City.CityName : "";
                string zipStr = !string.IsNullOrEmpty(ZipCode) ? $", מיקוד {ZipCode}" : "";
                return $"{Street} {HouseNumber}, {cityStr}{zipStr}".Trim();
            }
        }
    }
}
