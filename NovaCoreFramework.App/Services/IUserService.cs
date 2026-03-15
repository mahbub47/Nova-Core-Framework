using NovaCoreFramework.NovaCoreFramework.App.Models;

namespace NovaCoreFramework.NovaCoreFramework.App.Services;

public interface IUserService
{
    List<User> GetAll();
    User? GetById(int id);
    User Create(User user);
    bool Delete(int id);
}
