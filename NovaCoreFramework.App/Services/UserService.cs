using NovaCoreFramework.NovaCoreFramework.App.Models;

namespace NovaCoreFramework.NovaCoreFramework.App.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new()
    {
        new User {Id = 1, Name = "Mahbub Ahmed", Email = "mahbub@gmail.com"},
        new User {Id = 2, Name = "Izhan Kader", Email = "izhan@gmail.com"}
    };
    public User Create(User user)
    {
        user.Id = _users.Count + 1;
        _users.Add(user);
        return user;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if(user == null) return false;
        _users.Remove(user);
        return true;
    }

    public List<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        Console.WriteLine($"id = {id}");
        return _users.FirstOrDefault(u => u.Id == id);
    }

}