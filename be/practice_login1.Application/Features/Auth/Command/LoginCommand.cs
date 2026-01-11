using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using practice_login1.Application.Commons.Interfaces;
using practice_login1.Application.Commons.Messages.Auth.Login;
using practice_login1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Application.Features.Auth.Command
{
    public record LoginCommand(Login_req Login_Req):IRequest<Login_res>;
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Login_res>
    {
        private IConfiguration _configuration;
        private IApplicationDbContext _context;
        public LoginCommandHandler(IApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Login_res> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == request.Login_Req.Username);
            if (user == null)
            {
                throw new Exception("User not exist");
            }
            else
            {
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Login_Req.Password, user.PasswordHash);
                if (!isPasswordValid)
                {
                    throw new Exception("Invalid password");
                }
                else
                {
                    var token = GenerateToken(user); // Ensure JWTTokenGenerator is implemented and accessible
                    return new Login_res { Token = token }; // Assuming Login_res has a Token property
                }
            }
        }
        private string GenerateToken(User user)
        {
            List<Claim> claims = new List<Claim>() //Payload
            {
                new Claim("Username", user.Username),
                new Claim("ID", user.Id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("JWT:Key").Value!)); //Secret Key
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature); //Header

            var token =  new JwtSecurityToken(
               
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt; // Placeholder
        }
    }

    
}
