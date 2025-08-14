using DoctorLogin.Application.Interfaces;
using DoctorLogin.Domain.Interfaces;

namespace DoctorLogin.Application.Services
{
    public class DoctorLoginService : IDoctorLoginService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPasswordHasher _passwordHasher;

        public DoctorLoginService(IDoctorRepository doctorRepository, IPasswordHasher passwordHasher)
        {
            _doctorRepository = doctorRepository;
            _passwordHasher = passwordHasher;
        }

        public bool Login(string email, string password)
        {
            var doctor = _doctorRepository.GetByEmail(email);
            if (doctor == null) return false;

            return doctor.VerifyPassword(password, _passwordHasher);
        }
    }
}
