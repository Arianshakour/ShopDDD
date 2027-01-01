using ShopDDD.Application.Dtos.Permission;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Permission
{
    public interface IPermissionService
    {
        Result Create(CreatePermissionRequestDto request);
        Result GetById(int id);
        Result GetAll();
        Result Update(int id, UpdatePermissionRequestDto request);
        Result Delete(int id);
    }
}
