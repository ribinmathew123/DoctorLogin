using DoctorLogin.Domain.Entities;
using DoctorLogin.Domain.Interfaces;

namespace DoctorLogin.Infrastructure.Repositories
{
   
        public class DoctorRepository : IDoctorRepository
        {
            private readonly List<Doctor> _doctors = new();

            public DoctorRepository()
            {
                _doctors.Add(new Doctor(1, "Dr. John", "ribin@gmail.com", "12345"));
            }

            public Doctor GetByEmail(string email)
            {
                return _doctors.FirstOrDefault(d => d.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            }
        
    }
}
