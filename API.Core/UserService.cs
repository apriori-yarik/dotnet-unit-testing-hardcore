using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Core
{
    public class UserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEmailSender _emailSender;
        private readonly IClock _clock;

        public UserService(IUserRepository userRepo, IEmailSender emailSender, IClock clock)
        {
            _userRepo = userRepo;
            _emailSender = emailSender;
            _clock = clock;
        }

        public async Task<UserDto> RegisterAsync(RegisterUserRequest req, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Email)) throw new ArgumentException("Email required");
            if (_clock.Now.Year < 2000) throw new InvalidOperationException("Clock not configured correctly");

            var user = await _userRepo.CreateAsync(req.Email, req.Name, ct);
            await _emailSender.SendWelcomeEmailAsync(user, ct);

            return new UserDto(user.Id, user.Email, user.Name);
        }

        public async Task<UserDto?> GetAsync(int id, CancellationToken ct = default)
        {
            var user = await _userRepo.GetByIdAsync(id, ct);

            return user is null ? null : new UserDto(user.Id, user.Email, user.Name);
        }
    }
}
