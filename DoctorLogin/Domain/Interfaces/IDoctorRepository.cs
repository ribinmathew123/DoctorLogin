using DoctorLogin.Domain.Entities;

namespace DoctorLogin.Domain.Interfaces
{
    public interface IDoctorRepository
    {
        Doctor GetByEmail(string email);

    }
}
