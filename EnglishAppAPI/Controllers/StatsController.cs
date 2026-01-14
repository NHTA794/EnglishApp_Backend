using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // <--- 1. CẦN THÊM DÒNG NÀY
using EnglishAppAPI.Models;

namespace EnglishAppAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stats
        [HttpGet]
        [Authorize(Roles = "Admin")] // <--- 2. QUAN TRỌNG: Chỉ Admin mới gọi được hàm này
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var totalTopics = await _context.Topics.CountAsync();
                var totalVocab = await _context.Vocabularies.CountAsync();
                var totalUsers = await _context.Users.CountAsync();

                return Ok(new
                {
                    topics = totalTopics,
                    vocab = totalVocab,
                    users = totalUsers
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, "Lỗi Server: " + ex.Message);
            }
        }
    }
}