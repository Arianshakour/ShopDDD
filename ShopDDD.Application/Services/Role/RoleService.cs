using ShopDDD.Application.Dtos.Role;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Role
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IPermissionRepository _permissionRepository;
        public RoleService(IRoleRepository roleRepository, IPermissionRepository permissionRepository)
        {
            _roleRepository = roleRepository;
            _permissionRepository = permissionRepository;
        }

        public Result GetById(int id)
        {
            var role = _roleRepository.GetById(id);

            if (role == null)
                return ResultHelper.Failure("Role not found.");

            var permissionIds = role.Permissions.Select(x => x.PermissionId).ToList();

            var permissions = _permissionRepository.GetByIds(permissionIds);

            var response = new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                IsActive = role.IsActive,
                CreatedAt = role.CreatedAt,
                PermissionIds = permissionIds,
                PermissionNames = permissions.Select(x => x.Name).ToList()
            };

            return ResultHelper.Success("Role found successfully.", response);
        }

        public Result GetAll()
        {
            var roles = _roleRepository.GetAll();

            var allPermissionIds = roles.SelectMany(x => x.Permissions)
                                        .Select(x => x.PermissionId).Distinct().ToList();

            var permissions = _permissionRepository.GetByIds(allPermissionIds);

            var response = roles.Select(role =>
            {
                var permissionIds = role.Permissions
                    .Select(x => x.PermissionId)
                    .ToList();

                return new RoleResponseDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    IsActive = role.IsActive,
                    CreatedAt = role.CreatedAt,
                    PermissionIds = permissionIds,
                    PermissionNames = permissions
                        .Where(x => permissionIds.Contains(x.Id))
                        .Select(x => x.Name)
                        .ToList()
                };
            }).ToList();

            return ResultHelper.Success("Roles retrieved successfully.", response);
        }

        //public Result GetAll()
        //{
        //    var roles = _roleRepository.GetAll();

        //    var response = roles.Select(role => new RoleResponseDto
        //    {
        //        Id = role.Id,
        //        Name = role.Name,
        //        Description = role.Description,
        //        IsActive = role.IsActive,
        //        CreatedAt = role.CreatedAt,
        //        PermissionIds = role.Permissions.Select(x => x.PermissionId).ToList(),
        //        PermissionNames = role.Permissions
        //            .Select(x => _permissionRepository.GetById(x.PermissionId)?.Name ?? string.Empty)
        //            .ToList()
        //    }).ToList();

        //    return ResultHelper.Success("Roles retrieved successfully.", response);
        //}

        public Result Create(CreateRoleRequestDto request)
        {
            try
            {
                if (_roleRepository.ExistsByName(request.Name))
                    return ResultHelper.Failure("Role name already exists.");

                var role = ShopDDD.Domain.Entities.Role.Create(request.Name, request.Description);

                _roleRepository.Add(role);
                _roleRepository.SaveChanges();

                return ResultHelper.Success("Role created successfully.", role.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Update(int id, UpdateRoleRequestDto request)
        {
            var role = _roleRepository.GetById(id);

            if (role == null)
                return ResultHelper.Failure("Role not found.");

            try
            {
                if (role.Name != request.Name &&_roleRepository.ExistsByName(request.Name))
                    return ResultHelper.Failure("Role name already exists.");

                role.ChangeName(request.Name);
                role.ChangeDescription(request.Description);

                _roleRepository.SaveChanges();

                return ResultHelper.Success("Role updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Delete(int id)
        {
            var role = _roleRepository.GetById(id);

            if (role == null)
                return ResultHelper.Failure("Role not found.");

            try
            {
                _roleRepository.Delete(role);
                _roleRepository.SaveChanges();

                return ResultHelper.Success("Role deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result AddPermission(int roleId, int permissionId)
        {
            var role = _roleRepository.GetById(roleId);

            if (role == null)
                return ResultHelper.Failure("Role not found.");

            var permission = _permissionRepository.GetById(permissionId);

            if (permission == null)
                return ResultHelper.Failure("Permission not found.");

            try
            {
                role.AddPermission(permission.Id);

                _roleRepository.SaveChanges();

                return ResultHelper.Success("Permission added to role successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result RemovePermission(int roleId, int permissionId)
        {
            var role = _roleRepository.GetById(roleId);

            if (role == null)
                return ResultHelper.Failure("Role not found.");

            try
            {
                role.RemovePermission(permissionId);

                _roleRepository.SaveChanges();

                return ResultHelper.Success("Permission removed from role successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }
    }
}
