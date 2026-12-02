// BaseEntity.cs
namespace Model
{
    /// <summary>
    /// מחלקת בסיס אבסטרקטית לכל ישויות המערכת.
    /// מכילה את המפתח הראשי המשותף לכל הטבלאות במסד הנתונים.
    /// </summary>
    public abstract class BaseEntity
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
    }
}
