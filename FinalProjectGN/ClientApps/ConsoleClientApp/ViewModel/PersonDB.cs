using System;
using Model;

namespace ViewModel
{
    public abstract class PersonDB : BaseDB
    {
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person person = entity as Person;
            person.Id = (int)reader["Id"];
            person.FirstName = reader["FirstName"].ToString();
            person.LastName = reader["LastName"].ToString();
            person.Phone = reader["Phone"].ToString();
            person.Birthday = (DateTime)reader["Birthday"];
            person.CreateAt = (DateTime)reader["CreateAt"];
            person.PhotoFileName = reader["PhotoFileName"].ToString();
            person.Street = reader["Street"].ToString();
            person.HouseNumber = (int)reader["HouseNumber"];
            person.ZipCode = reader["ZipCode"] != DBNull.Value ? reader["ZipCode"].ToString() : null;

            int cityId = (int)reader["CityId"];
            person.City = CityDB.SelectById(cityId);

            return person;
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Person p = entity as Person;
            string zipVal = string.IsNullOrEmpty(p.ZipCode) ? "NULL" : $"N'{p.ZipCode}'";
            string photoVal = string.IsNullOrEmpty(p.PhotoFileName) ? "default_avatar.png" : p.PhotoFileName;
            return $"INSERT INTO PersonTBL (FirstName, LastName, CityId, Phone, Birthday, PhotoFileName, Street, HouseNumber, ZipCode) " +
                   $"VALUES (N'{p.FirstName}', N'{p.LastName}', {p.City.Id}, N'{p.Phone}', '{p.Birthday:yyyy-MM-dd}', " +
                   $"N'{photoVal}', N'{p.Street}', {p.HouseNumber}, {zipVal})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Person p = entity as Person;
            string zipVal = string.IsNullOrEmpty(p.ZipCode) ? "NULL" : $"N'{p.ZipCode}'";
            return $"UPDATE PersonTBL SET FirstName = N'{p.FirstName}', LastName = N'{p.LastName}', CityId = {p.City.Id}, " +
                   $"Phone = N'{p.Phone}', Birthday = '{p.Birthday:yyyy-MM-dd}', PhotoFileName = N'{p.PhotoFileName}', " +
                   $"Street = N'{p.Street}', HouseNumber = {p.HouseNumber}, ZipCode = {zipVal} WHERE Id = {p.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Person p = entity as Person;
            return $"DELETE FROM PersonTBL WHERE Id = {p.Id}";
        }

        public static Person SelectPersonById(int personId)
        {
            StudentDB studentDB = new StudentDB();
            Student student = studentDB.SelectById(personId);
            if (student != null) return student;

            TeacherDB teacherDB = new TeacherDB();
            Teacher teacher = teacherDB.SelectById(personId);
            if (teacher != null) return teacher;

            AdminDB adminDB = new AdminDB();
            Admin admin = adminDB.SelectById(personId);
            if (admin != null) return admin;

            return null;
        }
    }
}
