using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class User
    {
        public int Id { get; private set; }

        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;

        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        private readonly List<UserRole> _roles = [];

        public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

        private User() { }

        private User(
            string firstName,
            string lastName,
            string username,
            string email,
            string passwordHash)
        {
            FirstName = firstName;
            LastName = lastName;
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public static User Create(
            string firstName,
            string lastName,
            string username,
            string email,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.");

            return new User(
                firstName,
                lastName,
                username,
                email,
                passwordHash);
        }

        public void ChangeName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            FirstName = firstName;
            LastName = lastName;
        }

        public void ChangeUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            Username = username;
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            Email = email;
        }

        public void ChangePasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.");

            PasswordHash = passwordHash;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void AssignRole(int roleId)
        {
            if (roleId <= 0)
                throw new ArgumentException("Invalid role ID.");

            if (_roles.Any(x => x.RoleId == roleId))
                throw new InvalidOperationException("User already has this role.");

            _roles.Add(UserRole.Create(roleId));
        }

        public void RemoveRole(int roleId)
        {
            var userRole = _roles.FirstOrDefault(x => x.RoleId == roleId);

            if (userRole == null)
                throw new InvalidOperationException("User does not have this role.");

            _roles.Remove(userRole);
        }
    }
}
