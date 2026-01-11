using MediatR;
using practice_login1.Application.Commons.Interfaces;
using practice_login1.Application.Commons.Messages.User.CreateUser;
using practice_login1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Application.Features.Users.Commands
{
    // Define the CreateUserCommand record that implements IRequest with CreateUser_res as the response type
    public record CreateUserCommand(CreateUser_req request):IRequest<CreateUser_res>;
    //handler will be implemented here later
    public class CreateUserCommandHandler:IRequestHandler<CreateUserCommand, CreateUser_res>
    {
        private readonly IApplicationDbContext _context;
        public CreateUserCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<CreateUser_res> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var response = new CreateUser_res() { res_code = "000", res_des = "Success" };

            try
            {
                var User = new User
                {
                    Username = request.request.Username,
                    Email = request.request.Email,
                    PhoneNumber = request.request.PhoneNumber,
                    IsActive = false,
                    PasswordHash =BCrypt.Net.BCrypt.HashPassword(request.request.Password),
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(User);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                response.res_code = "500";
                response.res_des = $"Error: {ex.Message}";
            } 

              
                return response;
        }

    }
}
