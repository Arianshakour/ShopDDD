using ShopDDD.Application.Dtos.Role;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Role
{
    public interface IRoleService
    {
        Result Create(CreateRoleRequestDto request);
        Result GetById(int id);
        Result GetAll();
        Result Update(int id, UpdateRoleRequestDto request);
        Result Delete(int id);

        Result AddPermission(int roleId, int permissionId);
        Result RemovePermission(int roleId, int permissionId);
    }
}
