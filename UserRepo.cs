using System.ComponentModel.DataAnnotations;

namespace UserAPI
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }


        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }
    }

    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }

    public class MemoryUserRepository : IUserRepository
    {
        private readonly Dictionary<int, User> _users = new();
        private int _nextId = 1;

        // public IEnumerable<User> GetAll() => _users;
        public IEnumerable<User> GetAll() => _users.Values;

        // public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);
        public User? GetById(int id) => _users.TryGetValue(id, out var user) ? user : null;

        public void Add(User user)
        {
            user.Id = _nextId++;
            _users[user.Id] = user;
        }

        public void Update(User user)
        {
            // var existing = GetById(user.Id);
            // if (existing is null) return;
            // existing.Name = user.Name;
            // existing.Email = user.Email;
            // existing.Password = user.Password;
            if (_users.ContainsKey(user.Id))
                 _users[user.Id] = user;

        }

        public void Delete(int id)
        {
            // _users.RemoveAll(u => u.Id == id);
            _users.Remove(id);

        }
    }
}