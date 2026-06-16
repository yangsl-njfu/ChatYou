using AITest.Server.Data;
using AITest.Server.DTOs;
using AITest.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace AITest.Server.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]  //Controller为占位符
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public UserController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto requestDto)
        {
            //检查用户是否存在
            if (_dbContext.Users.Any(u => u.UserName == requestDto.UserName))
            {
                return BadRequest("User already exists");
            }

            var user = new User
            {
                UserName = requestDto.UserName,
                Password = requestDto.Password
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return Ok(new { success = true, message = "注册成功" });
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto requestDto)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.UserName == requestDto.Account);
            if (user == null) return BadRequest("User does not exist");
            if (user.Password != requestDto.Password) return BadRequest("Incorrect password");
            return Ok(new {success = true, message = "登陆成功"});
        }
    }
}
