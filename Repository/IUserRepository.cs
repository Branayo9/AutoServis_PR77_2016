using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Repository
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetByUsername(string username); 
    }
}
