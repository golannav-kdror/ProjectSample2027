// Role.cs
namespace Model
{
    /// <summary>
    /// מייצגת תפקיד/הרשאה במערכת (Admin, Teacher, Student) מתוך טבלת RoleTBL
    /// </summary>
    public class Role : BaseEntity
    {
        private string roleName;

        public string RoleName
        {
            get { return roleName; }
            set { roleName = value; }
        }

        public Role() { }
    }
}
