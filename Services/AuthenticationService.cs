using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository userRepository;
        private readonly ILoggerSerivce loggerSerivce;
        private User currentUser;
        public AuthenticationService(IUserRepository userRepository,ILoggerSerivce loggerSerivce)
        {
            this.userRepository = userRepository;
            this.loggerSerivce = loggerSerivce;
        }

        public User Login(string username, string password)
        {
            User user = userRepository.GetByUsername(username);
            if (user == null)
            {
                loggerSerivce.Log(LogType.WARNING,$"Logovanje nije uspelo. Korisnik '{username}' ne postoji!");
                throw new UnauthorizedAccessException("Korisnik ne postoji!");
            }

            if(user.Password != password)
            {
                loggerSerivce.Log(LogType.WARNING,$"Logovanje nije uspelo. Korisnik '{username}' uneo pogresnu lozinku.'");
                throw new UnauthorizedAccessException("Pogresna lozinka!");
            }

            currentUser = user;
            loggerSerivce.Log(LogType.INFO,$"Korisnik '{username}' uspesno ulogovan.");

            return currentUser;
        }

        public void Logout()
        {
            if(currentUser!=null)
            {
                loggerSerivce.Log(LogType.INFO,$"Korisnik '{currentUser.Username}' uspesno izlogovan.");
            }

            currentUser = null;
        }
        
       

        public User GetCurrentUser()
        {
            return currentUser;
        }

       
    }
}
