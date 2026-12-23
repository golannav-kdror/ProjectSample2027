using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class AdminDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Admin();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin admin = entity as Admin;
            base.CreateModel(admin);

            admin.AppointmentDate = (DateTime)reader["AppointmentDate"];
            admin.Department = reader["Department"].ToString();
            return admin;
        }

        public AdminsList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN AdminTBL ON PersonTBL.Id = AdminTBL.Id)";
            return new AdminsList(base.Select());
        }

        public Admin SelectById(int id)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN AdminTBL ON PersonTBL.Id = AdminTBL.Id) " +
                                  $"WHERE PersonTBL.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Admin : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Admin admin = entity as Admin;
            if (admin != null)
            {
                base.Insert(admin);
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, admin));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Admin admin = entity as Admin;
            if (admin != null)
            {
                base.Update(admin);
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, admin));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Admin admin = entity as Admin;
            if (admin != null)
            {
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, admin));
                base.Delete(admin);
            }
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Admin a = entity as Admin;
            return $"INSERT INTO AdminTBL (Id, AppointmentDate, Department) " +
                   $"VALUES ({a.Id}, '{a.AppointmentDate:yyyy-MM-dd}', N'{a.Department}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Admin a = entity as Admin;
            return $"UPDATE AdminTBL SET AppointmentDate = '{a.AppointmentDate:yyyy-MM-dd}', Department = N'{a.Department}' " +
                   $"WHERE Id = {a.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Admin a = entity as Admin;
            return $"DELETE FROM AdminTBL WHERE Id = {a.Id}";
        }
    }
}
