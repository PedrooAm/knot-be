using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using API.Data.Consts.ENConsts;
using API.Models.RequestModels;
using API.Models.ResponseModels;
using AutoMapper;
using BLL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IConfiguration configuration, IUserService userService, IMapper mapper)
        : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponseModel>> Register([FromBody] UserRequestModel user)
        {
            var getUser = await userService.GetUserByEmail(user.Email);

            if (getUser != null)
            {
                var errors = new List<string> { GenericConsts.Errors.EmailAlreadyTaken };

                return BadRequest(new BadResponseModel { Errors = errors });
            }

            else
            {
                CreatePasswordHash(user.Password, out byte[] passwordHash, out byte[] passwordSalt);

                user.PasswordSalt = passwordSalt;
                user.PasswordHash = passwordHash;

                var u = mapper.Map<User>(user);

                await userService.Insert(u);

                var loginResult = await Login(new LoginRequestModel() { Email = user.Email, Password = user.Password });

                var token = ((LoginResponseModel)((ObjectResult)loginResult.Result!).Value!).Token;

                RegisterResponseModel responseModel = new RegisterResponseModel()
                {
                    PasswordHash = user.PasswordHash,
                    PasswordSalt = user.PasswordSalt,
                    Token = token
                };

                return Ok(responseModel);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseModel>> Login([FromBody] LoginRequestModel user)
        {
            var getUser = await userService.GetUserByEmail(user.Email);

            if (getUser == null)
            {
                var errors = new List<string> { GenericConsts.Errors.UserPasswordIncorrect };

                return BadRequest(new BadResponseModel { Errors = errors });
            }
            else
            {
                if (!VerifyPasswordHash(user.Password, getUser.PasswordHash, getUser.PasswordSalt))
                {
                    var errors = new List<string> { GenericConsts.Errors.UserPasswordIncorrect };

                    return BadRequest(new BadResponseModel { Errors = errors });
                }
            }

            string token = CreateToken(getUser);

            var loginResponseModel = new LoginResponseModel
            {
                Token = token,
                UserId = getUser.Id
            };

            return Ok(loginResponseModel);
        }

        private string CreateToken(User userApi)
        {
            List<Claim> claims =
            [
                new Claim(ClaimTypes.Name, userApi.Name),
                new Claim(ClaimTypes.Email, userApi.Email)
            ];

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration.GetSection("AppSettings:Token").Value ?? string.Empty));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;

                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        private static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

                return computedHash.SequenceEqual(passwordHash);
            }
        }
    }
}
