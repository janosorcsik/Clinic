using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Clinic.Api.Helpers;
using Clinic.Core;
using Clinic.Core.Enums;
using Clinic.DAL;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Clinic.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppConfig _appConfig;

        public UserService(IUnitOfWork unitOfWork, IOptions<AppConfig> appConfig)
        {
            _unitOfWork = unitOfWork;
            _appConfig = appConfig.Value;
        }

        public string Authenticate(string email, string password)
        {
            var hashedPassword = password.HashPassword();

            var user = _unitOfWork.UserRepository.GetUserWithRole(email, hashedPassword);

            if (user?.UserId < 1)
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var secretKey = Encoding.ASCII.GetBytes(_appConfig.SecretCode);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.UserId.ToString()),
                        new Claim(ClaimTypes.Role, user.Role.Name),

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
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                return tokenHandler.WriteToken(token);
            }

            return null;
        }
    }
}
