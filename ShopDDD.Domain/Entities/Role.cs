using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class Role
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        private readonly List<RolePermission> _permissions = [];

        public IReadOnlyCollection<RolePermission> Permissions =>
            _permissions.AsReadOnly();

        private Role() { }

        private Role(string name, string description)
        {
            Name = name;
            Description = description;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public static Role Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Role name is required.");

            return new Role(name, description);
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Role name is required.");

            Name = name;
        }

        public void ChangeDescription(string description)
        {
            Description = description;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void AddPermission(int permissionId)
        {
            if (permissionId <= 0)
                throw new ArgumentException("Invalid permission ID.");

            if (_permissions.Any(x => x.PermissionId == permissionId))
                throw new InvalidOperationException("Permission already exists in this role.");

            _permissions.Add(RolePermission.Create(permissionId));
        }

        public void RemovePermission(int permissionId)
        {
            var permission = _permissions.FirstOrDefault(
                x => x.PermissionId == permissionId);

            if (permission == null)
                throw new InvalidOperationException("Permission not found in this role.");

            _permissions.Remove(permission);
        }
    }
}
