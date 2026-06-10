using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalManegement.Models;
using System.ComponentModel.DataAnnotations;

namespace PersonalManegement.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "AdminsOnly")]
    public class AdminsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminsController(AppDbContext db)
        {
            _db = db;
        }
        [HttpDelete]
        [Route("{userId}")]
        public ActionResult DeleteUser(int userId)
        {
            User user = _db.Users.SingleOrDefault(user=>user.UserId == userId);
            if (user == null)
            {
                return BadRequest("The user isn't here");
            }
            _db.Users.Remove(user);
            return Ok("The user deleted permanently");
        }
        [HttpGet]
        [Route("")]
        public ActionResult GetTheHighestNUsers(int n)
        {
            var users = _db.Users.Select(u => new
            {
                UserName = u.Name,
                TotalMinutes = u.Sessions.Where(s => s.Status == Status.Finished)
                .Sum(s => s.TotalTimeInMin)
            })
            .OrderByDescending(x => x.TotalMinutes).Take(n).ToList();
            return Ok(users);
        }
    }
}
