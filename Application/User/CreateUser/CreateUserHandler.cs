using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.IRepositories;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.User.CreateUser
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
    {
        private readonly IRepository<Domain.Entities.User> _userRepository;
        private readonly IPasswordHasher _hasher;

        public CreateUserHandler(IRepository<Domain.Entities.User> userRepository, IPasswordHasher hasher)
        {
            _userRepository = userRepository;
            _hasher = hasher;
        }

        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var exists = (await _userRepository.GetAsync(u => u.Email == request.Email)).Any();
            if (exists) throw new Exception("Email already exists.");

            var user = new Domain.Entities.User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = _hasher.Hash(request.Password),
                Role = Enum.Parse<UserRole>(request.Role),
                IsActive = true
            };

            await _userRepository.AddAsync(user);
            return user.Id;
        }
    }
}
