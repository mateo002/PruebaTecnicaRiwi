using MediatR;
using PruebaTecnicaRenting.Application.Auth;
using PruebaTecnicaRenting.Domain.IRepositories;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Login
{
    internal class LoginHandler : IRequestHandler<LoginCommand, LoginResponse?>
    {
        private readonly IRepository<Domain.Entities.User> _userRepository;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenService _jwt;

        public LoginHandler(
            IRepository<Domain.Entities.User> userRepository,
            IPasswordHasher hasher,
            IJwtTokenService jwt)
        {
            _userRepository = userRepository;
            _hasher = hasher;
            _jwt = jwt;
        }

        public async Task<LoginResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAsync(
                u => u.Email == request.Email && u.IsActive,
                isTracking: false);

            var user = users.FirstOrDefault();
            if (user is null) return null;

            if (!_hasher.Verify(user.PasswordHash, request.Password))
                return null;

            var token = _jwt.GenerateToken(user);
            return new LoginResponse(token, user.FullName, user.Role.ToString());
        }
    }
}
