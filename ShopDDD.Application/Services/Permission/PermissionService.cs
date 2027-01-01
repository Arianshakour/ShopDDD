using ShopDDD.Application.Dtos.Permission;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Permission
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        public PermissionService(IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }

        public Result GetById(int id)
        {
            var permission = _permissionRepository.GetById(id);

            if (permission == null)
                return ResultHelper.Failure("Permission not found.");

            var response = new PermissionResponseDto
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description,
                IsActive = permission.IsActive,
                CreatedAt = permission.CreatedAt
            };

            return ResultHelper.Success("Permission found successfully.", response);
        }

        public Result GetAll()
        {
            var permissions = _permissionRepository.GetAll();

            var response = permissions.Select(x => new PermissionResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            }).ToList();

            return ResultHelper.Success("Permissions retrieved successfully.", response);
        }

        public Result Create(CreatePermissionRequestDto request)
        {
            try
            {
                if (_permissionRepository.ExistsByName(request.Name))
                    return ResultHelper.Failure("Permission name already exists.");

                var permission = ShopDDD.Domain.Entities.Permission.Create(
                    request.Name,
                    request.Description);

                _permissionRepository.Add(permission);
                _permissionRepository.SaveChanges();

                return ResultHelper.Success(
                    "Permission created successfully.",
                    permission.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Update(int id, UpdatePermissionRequestDto request)
        {
            var permission = _permissionRepository.GetById(id);

            if (permission == null)
                return ResultHelper.Failure("Permission not found.");

            try
            {
                if (permission.Name != request.Name &&
                    _permissionRepository.ExistsByName(request.Name))
                    return ResultHelper.Failure("Permission name already exists.");

                permission.ChangeName(request.Name);
                permission.ChangeDescription(request.Description);

                _permissionRepository.SaveChanges();

                return ResultHelper.Success("Permission updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Delete(int id)
        {
            var permission = _permissionRepository.GetById(id);

            if (permission == null)
                return ResultHelper.Failure("Permission not found.");

            try
            {
                _permissionRepository.Delete(permission);
                _permissionRepository.SaveChanges();

                return ResultHelper.Success("Permission deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }
    }
}
