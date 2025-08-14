namespace DoctorLogin.Application.Interfaces
{
    public interface IDoctorLoginService
    {
        bool Login(string email, string password);

    }
}
