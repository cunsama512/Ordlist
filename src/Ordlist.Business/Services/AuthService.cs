using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepo;

        public AuthService(UserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public (bool Success, User? User, string Message) Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (false, null, "Vui lòng nhập đầy đủ thông tin!");

            var user = _userRepo.Authenticate(username.Trim(), password);
            if (user == null)
                return (false, null, "Sai tài khoản hoặc mật khẩu!");

            return (true, user, "Đăng nhập thành công.");
        }

        public List<User> GetUsers(bool includeInactive = true) => _userRepo.GetAllUsers(includeInactive);

        public (bool Success, string Message) CreateUser(string username, string password, string fullName, UserRole role, bool isAdmin)
        {
            if (!isAdmin) return (false, "Chỉ Quản lý (Admin) mới có quyền tạo tài khoản!");
            if (string.IsNullOrWhiteSpace(username)) return (false, "Tên đăng nhập không được để trống!");
            if (string.IsNullOrWhiteSpace(fullName)) return (false, "Họ tên không được để trống!");
            if (string.IsNullOrEmpty(password) || password.Length < 6) return (false, "Mật khẩu tối thiểu 6 ký tự!");

            try
            {
                _userRepo.AddUser(username, password, fullName, role);
                return (true, $"Đã tạo tài khoản [{username.Trim()}] ({role}) thành công.");
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE"))
            {
                return (false, $"Tên đăng nhập '{username.Trim()}' đã tồn tại!");
            }
        }

        public (bool Success, string Message) UpdateUser(int userId, string fullName, UserRole role, bool isActive, int currentAdminId, bool isAdmin)
        {
            if (!isAdmin) return (false, "Chỉ Quản lý (Admin) mới có quyền sửa tài khoản!");
            if (string.IsNullOrWhiteSpace(fullName)) return (false, "Họ tên không được để trống!");
            if (userId == currentAdminId && !isActive) return (false, "Không được phép tự khóa tài khoản đang đăng nhập!");

            _userRepo.UpdateUser(userId, fullName, role, isActive);
            return (true, "Đã cập nhật thông tin nhân viên thành công.");
        }

        public (bool Success, string Message) ResetPassword(int userId, string newPassword, bool isAdmin)
        {
            if (!isAdmin) return (false, "Chỉ Quản lý (Admin) mới có quyền cấp lại mật khẩu!");
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                return (false, "Mật khẩu cấp lại tối thiểu 6 ký tự!");

            _userRepo.UpdatePassword(userId, newPassword);
            return (true, "Đã cấp lại mật khẩu mới thành công!");
        }

        public (bool Success, string Message) ChangeOwnPassword(int userId, string oldPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
                return (false, "Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!");
            if (newPassword.Length < 6)
                return (false, "Mật khẩu mới tối thiểu 6 ký tự!");
            if (!_userRepo.VerifyCurrentPassword(userId, oldPassword))
                return (false, "Mật khẩu hiện tại không đúng!");

            _userRepo.UpdatePassword(userId, newPassword);
            return (true, "Đổi mật khẩu cá nhân thành công!");
        }

        public (bool Success, string Message) DeactivateUser(int userId, int currentAdminId, bool isAdmin)
        {
            if (!isAdmin) return (false, "Chỉ Quản lý (Admin) mới có quyền khóa/xóa tài khoản!");
            if (userId == currentAdminId) return (false, "Không thể tự xóa tài khoản Admin đang đăng nhập!");

            _userRepo.DeactivateUser(userId);
            return (true, "Đã khóa tài khoản nhân viên.");
        }
    }
}
