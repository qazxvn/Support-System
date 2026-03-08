using ClassLibrary1.Tickets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Server.DataBase;
using Server.Hubs;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/support")]
public class SupportController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHubContext<ChatHub, IChatHub> _hubContext;
    
    public SupportController(AppDbContext context, IHubContext<ChatHub, IChatHub> hubContext)
    {
        _hubContext = hubContext;
        _context = context;
    }

    [HttpPost("CloseTicket")]
    public async Task<IActionResult> CloseTicket([FromBody] CloseTicketDto dto)
    {
        // можно трайнуть удалить проверку в первом if
        if (ModelState.IsValid)
        {
            var ticket = await _context.Ticket.FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (ticket is null) return BadRequest("Тикет не найден в базе");

            var userWhoCreateTicket = await _context.Users.FirstOrDefaultAsync(u => u.Id == ticket.UserId);

            if (userWhoCreateTicket is null) return BadRequest();

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user is null) return BadRequest("Саппорт не найден");
        
            ticket.IsAnswered = true;
            _context.Update(ticket);

            var ticketAnswer = new TicketAnswer
            {
                Answer = dto.Answer,
                AnswerTime = DateTime.Now,
                SupportName = user.UserName,
                TicketId = ticket.Id
            };

            await _context.TicketAnswer.AddAsync(ticketAnswer);
            await _context.SaveChangesAsync();
            
            await _hubContext.Clients.Group(userWhoCreateTicket.Email).
                ReceiveSupportAnswer(ticket.TicketName, dto.Answer, dto.Id);

            return Ok();
        }
        else
        {
            return BadRequest();
        }
    }
    
    [HttpGet("GetTickets")]
    public async Task<IActionResult> GetTickets()
    {
        var tickets = await _context.Ticket.Where(t => t.IsAnswered == false)
            .Select(t => new GetUnclosedTickets(t.Id, t.TicketName, t.TicketContent, t.SenderName, t.CreateTime))
            .ToListAsync();

        return Ok(tickets);
    }
}