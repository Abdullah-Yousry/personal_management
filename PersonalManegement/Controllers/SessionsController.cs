using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalManegement.Models;
using System.Security.Claims;

namespace PersonalManegement.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class SessionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SessionsController(AppDbContext db)
        {
            _db = db;
        }
        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // prop has just getter

        [HttpPost]
        [Route("CreateSession")]
        public ActionResult<int> CreateSession(int categoryId)
        {
            if(!_db.Categories.Any(c => c.UserId == UserId && c.CategoryId == categoryId))
            {
                return BadRequest("Category Id isn't found");
            }
            Session session = new Session
            {
                TotalTimeInMin = 0,
                Status = Status.Pending,
                Date = null,
                CategoryId = categoryId,
                UserId = UserId,
                Description = "",
            };
            _db.Sessions.Add(session);
            _db.SaveChanges();
            return Ok(session.SessionId);
        }
        [HttpPut]
        [Route("RunSession/{sessionId}")]
        public ActionResult RunSession(int sessionId)
        {
            Session session = _db.Sessions.SingleOrDefault(session => session.UserId == UserId && session.SessionId == sessionId);
            if (session == null)
            {
                return NotFound();
            }
            if(session.Status == Status.Finished)
            {
                return BadRequest("This sesstion is finished. Create a new one");
            }
            if (_db.Sessions.Any(session => session.UserId == UserId && session.Status == Status.Running))
            {
                return BadRequest("Finish the session that in your hand first");
            }
            if (session.Status == Status.Pending) // First Run the sesstion
            {
                session.Date = DateTime.UtcNow;
            }
            session.StartTime= DateTime.UtcNow;
            session.Status = Status.Running;
            _db.SaveChanges();
            return Ok("The session is runing now");
        }

        [HttpPut]
        [Route("PauseSession/{sessionId}")]
        public ActionResult PauseSession(int sessionId)
        {
            Session session = _db.Sessions.SingleOrDefault(session => session.UserId== UserId && session.SessionId==sessionId);
            if (session == null)
            {
                return NotFound();
            }
            if (session.Status != Status.Running)
            {
                return BadRequest("This session isn't Running to pause");
            }
            TimeSpan duration = DateTime.UtcNow - session.StartTime.Value;
            session.TotalTimeInMin += (int)duration.TotalMinutes;
            session.StartTime = null;
            session.Status = Status.Paused;
            _db.SaveChanges();
            return Ok("The session is paused");
        }

        [HttpPut]
        [Route("FinshSession/{sessionId}")]
        public ActionResult FinshSession(int sessionId, [FromBody] SessionDescriptionDto dto)
        {
            string description = dto.Description;
            Session session = _db.Sessions.SingleOrDefault(session => session.UserId == UserId && session.SessionId == sessionId);
            if (session == null)
            {
                return NotFound();
            }
            if (session.Status == Status.Finished)
            {
                return BadRequest("This session is finished already");
            }
            if (session.Status != Status.Paused)
            {
                return BadRequest("You must pause this session first");
            }
            if (session.TotalTimeInMin == 0)
            {
                return BadRequest("you didn't do anything in this session. you can delete it");
            }
            if(description.Length > 300)
            {
                return BadRequest("Your description is to long");
            }
            if(string.IsNullOrWhiteSpace(description))
            {
                return BadRequest("Your description is empty");
            }
            session.StartTime = null;
            session.Status = Status.Finished;
            session.Description= description;
            _db.SaveChanges();
            return Ok("The session is Finishd");
        }

        [HttpDelete]
        [Route("DeleteSession/{sessionId}")]
        public ActionResult DeleteSession(int sessionId)
        {
            Session session = _db.Sessions.SingleOrDefault(session => session.UserId == UserId && session.SessionId == sessionId);
            if (session == null)
            {
                return NotFound();
            }
            _db.Sessions.Remove(session);
            _db.SaveChanges();
            return Ok("The session is deleted permanently");
        }
        // Analytical
        [HttpGet]
        [Route("DaySummary")]
        public ActionResult GetDaySummary([FromQuery]  DateOnly targetDate)
        {
            DateTime startDay = targetDate.ToDateTime(TimeOnly.MinValue);
            DateTime endDay = targetDate.ToDateTime(TimeOnly.MaxValue);
            var result = _db.Sessions.Where(session => session.UserId == UserId 
            && session.Status == Status.Finished
            && session.Date >= startDay && session.Date <= endDay) 
                .GroupBy(session => session.Category)
                .Select(group => new
                {
                    category = group.Key.ToString(),
                    totalMinutes = group.Sum(g => g.TotalTimeInMin),
                    sessionsCount = group.Count(),
                }).ToList();
            return Ok(result);
        }
        [HttpGet]
        [Route("DaySummaryWithDescription")]
        public ActionResult GetDaySummaryWithDescription([FromQuery] DateOnly targetDate)
        {
            DateTime startDay = targetDate.ToDateTime(TimeOnly.MinValue);
            DateTime endDay = targetDate.ToDateTime(TimeOnly.MaxValue);
            var result = _db.Sessions.Where(session => session.UserId == UserId
            && session.Status == Status.Finished
            && session.Date >= startDay && session.Date <= endDay)
                .GroupBy(session => session.Category)
                .Select(group => new
                {
                    category = group.Key.ToString(),
                    totalMinutes = group.Sum(g => g.TotalTimeInMin),
                    sessionsCount = group.Count(),
                    description = group.Select(g=> $"{g.Description} ({g.TotalTimeInMin})")
                }).ToList();
            return Ok(result);
        }
        [HttpGet]
        [Route("SummaryOfDays")]
        public ActionResult GetSummaryOfDays([FromQuery] DateOnly targetDate, int move) 
        {
            move = Math.Abs(move);
            DateTime startDate = targetDate.AddDays(-move).ToDateTime(TimeOnly.MinValue);
            var result = _db.Sessions.Where(session => session.UserId == UserId
            && session.Status == Status.Finished
            && session.Date >= startDate)
                .AsEnumerable() // make c# is respoonsible of grouping
                .GroupBy(session => DateOnly.FromDateTime(session.Date.Value))
                .Select(dayGroup => new
                {
                    day = dayGroup.Key,
                    categories = dayGroup.GroupBy(session2 => session2.Category, (key, sessionGroup) => new
                    {
                        category = key.ToString(),
                        totalMinutes = sessionGroup.Sum(g => g.TotalTimeInMin),
                        sessionsCount = sessionGroup.Count(),
                    }).ToList(),
                })
                .OrderByDescending(day=>day.day)
                .ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("AllSessions")]
        public ActionResult<IEnumerable<Session>> GetAllSessions()
        {
            var result = _db.Sessions.Where(session => session.UserId == UserId).ToList();
            return Ok(result);
        }
    }
}
