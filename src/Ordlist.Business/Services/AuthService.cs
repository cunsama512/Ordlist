using Ordlist.Core.Entities;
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
    }
}
