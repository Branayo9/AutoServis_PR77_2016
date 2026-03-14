using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public interface IAuthenticationService
    {

        User Login(string username, string password);
        void Logout();
        
        User GetCurrentUser();
    }
}
