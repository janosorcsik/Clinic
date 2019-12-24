using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Clinic.Api.Models;
using Clinic.Core;
using Clinic.Core.Enums;
using Clinic.DAL.Dtos;
using Clinic.DAL.UnitOfWork;
using Clinic.DB;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Clinic.Api.Services
{
    public class UserService : IUserService
    {
        private readonly ClinicContext _context;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly AppConfig _appConfig;

        public UserService(ClinicContext context, IUnitOfWorkFactory unitOfWorkFactory, IOptions<AppConfig> appConfig)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _appConfig = appConfig.Value;
        }

        public async Task<string> AuthenticateAsync(string email, string password)
        {
            UserWithRoleDto user;
            using (var unitOfWork = _unitOfWorkFactory.CreateUnitOfWork(_context))
            {
                user = await unitOfWork.UserRepository.GetUserWithRoleAsync(email).ConfigureAwait(false);
            }

            if (user?.Password.VerifyHashedPassword(password) == true)
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var secretKey = Encoding.ASCII.GetBytes(_appConfig.SecretCode);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new List<Claim>
                    {
                        new Claim(ClaimTypes.Role, user.Role.Name),
                        new Claim(ClaimTypes.Name, user.UserId.ToString()),

                        new Claim(nameof(Policy.CanViewPatient), user.Role.CanViewPatient.ToString()),
                        new Claim(nameof(Policy.CanEditPatient), user.Role.CanEditPatient.ToString()),
                        new Claim(nameof(Policy.CanDeletePatient), user.Role.CanDeletePatient.ToString()),

                        new Claim(nameof(Policy.CanViewTherapist), user.Role.CanViewTherapist.ToString()),
                        new Claim(nameof(Policy.CanEditTherapist), user.Role.CanEditTherapist.ToString()),
                        new Claim(nameof(Policy.CanDeleteTherapist), user.Role.CanDeleteTherapist.ToString()),

                        new Claim(nameof(Policy.CanEditClinicOpeningHours), user.Role.CanEditClinicOpeningHours.ToString()),
                        new Claim(nameof(Policy.CanEditClinicPicture), user.Role.CanEditClinicPicture.ToString()),
                        new Claim(nameof(Policy.CanEditClinicText), user.Role.CanEditClinicText.ToString()),

                        new Claim(nameof(Policy.CanEditAppointment), user.Role.CanEditAppointment.ToString()),
                        new Claim(nameof(Policy.CanViewAnotherTherapistsAppointment), user.Role.CanViewAnotherTherapistsAppointment.ToString()),
                        new Claim(nameof(Policy.CanDeleteAppointment), user.Role.CanDeleteAppointment.ToString()),
                    }),
                    Expires = DateTime.UtcNow.AddDays(7),
                    IssuedAt = DateTime.UtcNow,
                    NotBefore = DateTime.UtcNow,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                return tokenHandler.WriteToken(token);
            }

            return null;
        }
    }
}