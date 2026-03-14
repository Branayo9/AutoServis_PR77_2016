using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AutoServis.Repository
{
    public class JsonUserRepository : IUserRepository
    {
        //private const string FilePath = "Data/users.json";
        private readonly string FilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName,"Data","users.json");

        public List<User> GetAllUsers()
        {
            if (!File.Exists(FilePath))
            {
                return new List<User>();
            }

            string fileContent = File.ReadAllText(FilePath);

            List<User> users = JsonSerializer.Deserialize<List<User>>(fileContent);

            if(users == null)
            {
                return new List<User>();
            }

            return users;
        }

        public User GetByUsername(string username)
        {
            return GetAllUsers().FirstOrDefault(x => x.Username == username);
        }
    }
}
