// StudentStatus.cs
namespace Model
{
    /// <summary>
    /// מייצגת סטטוס סטודנט (מועמד, מן המניין, בוגר, הפסקת לימודים) מתוך טבלת StudentStatusTBL
    /// </summary>
    public class StudentStatus : BaseEntity
    {
        private string statusName;

        public string StatusName
        {
            get { return statusName; }
            set { statusName = value; }
        }

        public StudentStatus() { }
    }
}
