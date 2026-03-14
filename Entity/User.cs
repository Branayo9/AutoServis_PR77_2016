using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AutoServis.Entity
{
    public class User
    {
        public Guid ID { get; private set; }

        public string Username { get; private set; }

        public string Password { get; private set; }

        public string Name { get; private set; }
        public string Surname { get; private set; }

        public Role Role { get; private set; }

        [JsonConstructor]


        public User(Guid id, string username, string password, string name, string surname, Role role)
        {

            ID = id;
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            Role = role;


        }

        public User(string username, string password, string name, string surname, Role role) {
            
            ID = Guid.NewGuid();    
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            Role = role;

        
        }
    }
}
