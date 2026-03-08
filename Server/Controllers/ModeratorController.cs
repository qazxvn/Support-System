using ClassLibrary1.Other;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.DataBase;
using Server.ServerDto;

namespace Server.Controllers;

[ApiController]
[Route("api/moderator")]
public class ModeratorController : ControllerBase
{
    private readonly AppDbContext _context;

    public ModeratorController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("getSupports")]
    public async Task<IActionResult> GetSupports()
    {
        var supports = await _context.Users.Where(x => x.Role == "Сотрудник поддержки")
            .Select(s => new SupportsDto
            {
                Id = s.Id,
                SupportName = s.UserName
            }).ToListAsync();

        return Ok(supports);
    }

    [HttpPost("DeleteSupport")]
    public async Task<IActionResult> DeleteSupport([FromBody] DeleteSupportDto supportDto)
    {
        if (ModelState.IsValid)
        {
            var support = await _context.Users.FirstOrDefaultAsync(x => x.Id == supportDto.Id);

            if (support is null) return BadRequest();

            _context.Users.Remove(support);
            await _context.SaveChangesAsync();

            return Ok();
        }
        else
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            return BadRequest(new { Errors = errors });
        }
    }
}