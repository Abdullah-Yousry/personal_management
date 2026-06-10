using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PersonalManegement.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PersonalManegement.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtOptions _jwtOptions;
        public UsersController(AppDbContext db, JwtOptions jwtOptions)
        {
            _db = db;
            _jwtOptions = jwtOptions;
        }

        [HttpPost]
        [Route("Register")]
        public ActionResult<int> Register(UserRegisterDto userDto)
        {
            // Check On Email 
            if(_db.Users.Any(u=>u.Email == userDto.Email))
            {
                return BadRequest("The email is already exist");
            }
            User user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                //PasswordHash = userDto.Password,
                Role = UserRole.User,
            };
            var defaultCategory = new Category
            {
                Name = "General",
                User = user, // EF will assign UserId with user.Id
            };
            _db.Users.Add(user);
            _db.Categories.Add(defaultCategory);
            _db.SaveChanges();
            return Ok(user.UserId);
        }

        [HttpGet]
        [Route("{userId}")] // Must send userId
        public ActionResult<User> getUser(int userId)
        {
            User user = _db.Users.FirstOrDefault(u => u.UserId == userId);
            return user == null? NotFound($"The user that have id: {userId} is'nt found") : Ok(user);
        }

        [HttpGet]
        [Route("")] 
        public ActionResult<User> geAlltUsers()
        {
            return Ok(_db.Users.ToList());
        }
        [HttpPost]
        [Route("LogIn")]
        public ActionResult<string> LogIn(AuthenticationRequest request)
        {
            User user = _db.Users.SingleOrDefault(user => user.Email == request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid Email or Password");
            }
            //  Generate Access token 
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.Lifetime),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey)), SecurityAlgorithms.HmacSha256),
                // User data
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new (ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new (ClaimTypes.Email, user.Email),
                    new (ClaimTypes.Role, user.Role.ToString()),
                })
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor); // Token as object
            var accessToken = tokenHandler.WriteToken(securityToken); // token as a string
            return Ok(accessToken);
        }
    }
}