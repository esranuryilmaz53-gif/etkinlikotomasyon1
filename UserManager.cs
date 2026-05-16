using System.Collections.Generic;
using System.Linq;

namespace EtkinlikOtomasyonSistemi
{
    public class UserManager
    {
        public List<User> Users { get; set; }

        public UserManager()
        {
            Users = new List<User>();
            Users.Add(new Admin("EsranurYılmaz", "esra123"));
            Users.Add(new Admin("ElifBeyzaYıldız", "elif123"));
            Users.Add(new Student("AhmetOgrenci", "0000"));
        }

        public User Login(string username, string password) => Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        public bool Register(string username, string password)
        {
            if (Users.Any(u => u.Username.ToLower() == username.ToLower())) return false;
            Users.Add(new Student(username, password));
            return true;
        }

        public bool PromoteToPresident(string username, string clubName)
        {
            User foundUser = Users.Find(u => u.Username.ToLower() == username.ToLower());
            if (foundUser != null && foundUser is Student)
            {
                Users.Remove(foundUser);
                Users.Add(new ClubPresident(foundUser.Username, foundUser.Password, clubName));
                return true;
            }
            return false;
        }

        public object GetUserListForAdmin()
        {
            return Users.Where(u => !(u is Admin))
                        .Select(u => new { KullanıcıAdı = u.Username, Görevi = u is ClubPresident cp ? $"{u.Role} ({cp.ClubName})" : u.Role })
                        .ToList();
        }
    }
}