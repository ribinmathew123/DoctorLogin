using DoctorLogin.Domain.Interfaces;

namespace DoctorLogin.Domain.Entities
{
    public class Doctor
    {

      
            public int Id { get; private set; }
            public string Name { get; private set; }
            public string Email { get; private set; }
            private string PasswordHash { get; set; }

            public Doctor(int id, string name, string email, string passwordHash)
            {
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required");
                if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required");
                if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required");

                Id = id;
                Name = name;
                Email = email;
                PasswordHash = passwordHash;
            }

            public bool VerifyPassword(string password, IPasswordHasher hasher)
            {
                return hasher.Verify(PasswordHash, password);
            }

        }
}
