using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class UserRole
    {
        public int Id { get; private set; }

        public int RoleId { get; private set; }

        private UserRole() { }

        private UserRole(int roleId)
        {
            RoleId = roleId;
        }

        internal static UserRole Create(int roleId)
        {
            if (roleId <= 0)
                throw new ArgumentException("Invalid role ID.");

            return new UserRole(roleId);
        }
    }
}
