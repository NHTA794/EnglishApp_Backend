using EnglishAppAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnglishAppAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VocabularyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VocabularyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách từ vựng theo TopicId
        [HttpGet("ByTopic/{topicId}")]
        public async Task<ActionResult<IEnumerable<Vocabulary>>> GetVocabulariesByTopic(int topicId)
        {
            return await _context.Vocabularies
                                 .Where(v => v.TopicId == topicId)
                                 .ToListAsync();
        }

        // 2. Thêm 1 từ vựng mới (Chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Vocabulary>> PostVocabulary(Vocabulary vocabulary)
        {
            _context.Vocabularies.Add(vocabulary);
            await _context.SaveChangesAsync();
            return Ok(vocabulary);
        }

        // --- TÍNH NĂNG MỚI: THÊM NHIỀU TỪ VỰNG CÙNG LÚC ---
        // POST: api/Vocabulary/bulk
        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")] // Bảo mật: Chỉ Admin mới được thêm
        public async Task<ActionResult<IEnumerable<Vocabulary>>> PostBulkVocabulary(List<Vocabulary> vocabList)
        {
            // Kiểm tra danh sách trống
            if (vocabList == null || vocabList.Count == 0)
            {
                return BadRequest("Danh sách trống!");
            }

            try
            {
                // Thêm toàn bộ danh sách vào Database
                _context.Vocabularies.AddRange(vocabList);
                await _context.SaveChangesAsync();

                return Ok(vocabList); // Trả về danh sách đã thêm thành công
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi Server: " + ex.Message);
            }
        }
        // ---------------------------------------------------

        // 3. Xóa từ vựng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVocabulary(int id)
        {
            var vocab = await _context.Vocabularies.FindAsync(id);
            if (vocab == null)
            {
                return NotFound();
            }

            _context.Vocabularies.Remove(vocab);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 4. Sửa từ vựng
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutVocabulary(int id, Vocabulary vocabulary)
        {
            if (id != vocabulary.Id) return BadRequest();

            _context.Entry(vocabulary).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Vocabularies.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }
    }
}