using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            user.Id = (int)reader["Id"];
            user.Username = reader["Username"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.IsActive = (bool)reader["IsActive"];

            int roleId = (int)reader["Role"];
            user.Role = RoleDB.SelectById(roleId);

            int personId = (int)reader["PersonId"];
            switch (roleId)
            {
                case 1:
                    user.Person = new AdminDB().SelectById(personId);
                    break;
                case 2:
                    user.Person = new TeacherDB().SelectById(personId);
                    break;
                case 3:
                    user.Person = new StudentDB().SelectById(personId);
                    break;
                default:
                    user.Person = PersonDB.SelectPersonById(personId);
                    break;
            }

            return user;
        }

        public UsersList SelectAll()
        {
            command.CommandText = "SELECT * FROM UserTBL";
            return new UsersList(base.Select());
        }

        public User SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM UserTBL WHERE Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as User : null;
        }

        public User SelectByUsername(string username)
        {
            command.CommandText = $"SELECT * FROM UserTBL WHERE Username = N'{username}'";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as User : null;
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            User u = entity as User;
            int isActiveVal = u.IsActive ? 1 : 0;
            return $"INSERT INTO UserTBL (Username, PasswordHash, Role, PersonId, IsActive) " +
                   $"VALUES (N'{u.Username}', N'{u.PasswordHash}', {u.Role.Id}, {u.Person.Id}, {isActiveVal})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            User u = entity as User;
            int isActiveVal = u.IsActive ? 1 : 0;
            return $"UPDATE UserTBL SET Username = N'{u.Username}', PasswordHash = N'{u.PasswordHash}', " +
                   $"Role = {u.Role.Id}, PersonId = {u.Person.Id}, IsActive = {isActiveVal} WHERE Id = {u.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            User u = entity as User;
            return $"DELETE FROM UserTBL WHERE Id = {u.Id}";
        }
    }
}
