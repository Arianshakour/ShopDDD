using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class RolePermission
    {
        public int Id { get; private set; }

        public int PermissionId { get; private set; }

        private RolePermission() { }

        private RolePermission(int permissionId)
        {
            PermissionId = permissionId;
        }

        internal static RolePermission Create(int permissionId)
        {
            if (permissionId <= 0)
                throw new ArgumentException("Invalid permission ID.");

            return new RolePermission(permissionId);
        }
    }

}
