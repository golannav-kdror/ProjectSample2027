using System;

namespace Model
{
    /// <summary>
    /// מייצגת מנהל מערכת בקמפוס (טבלת AdminTBL).
    /// יורשת מ-Person ומכילה פרטים ייחודיים למנהל (תאריך מינוי ותפקיד/מחלקה ניהולית).
    /// </summary>
    public class Admin : Person
    {
        private DateTime appointmentDate = DateTime.Today;
        private string department;

        public DateTime AppointmentDate
        {
            get { return appointmentDate; }
            set { appointmentDate = value; }
        }

        public string Department
        {
            get { return department; }
            set { department = value; }
        }

        // שדה מחושב (אינו נשמר במסד הנתונים): ותק בתפקיד ניהולי בשנים
        public int ManagementYears
        {
            get
            {
                int years = DateTime.Today.Year - AppointmentDate.Year;
                if (AppointmentDate.Date > DateTime.Today.AddYears(-years))
                {
                    years--;
                }
                return years < 0 ? 0 : years;
            }
        }

        public Admin() { }
    }
}
