using DoctorLogin.Domain.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace DoctorLogin.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {

        public string Hash(string password)
        {

            //using var sha256 = SHA256.Create();

            //var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            //var hash = Convert.ToBase64String(bytes);
            //return hash;

            var hash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            return hash;

        }

        public bool Verify(string hashedPassword, string inputPassword)
        {
            return hashedPassword == inputPassword;
        }
    }
}
