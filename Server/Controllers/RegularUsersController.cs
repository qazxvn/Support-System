using ClassLibrary1.Other;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Server.DataBase;
using Server.Hubs;
using Server.Models;
using Server.ServerDto;

namespace Server.Controllers;

[ApiController]
[Route("api/regularUser")]
public class RegularUsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IHubContext<ChatHub, IChatHub> _hubContext;

    public RegularUsersController(AppDbContext context, UserManager<User> userManager, IHubContext<ChatHub, IChatHub> iHubContext)
    {
        _context = context;
        _userManager = userManager;
        _hubContext = iHubContext;
    }

    [HttpPost("createticket")]
    public async Task<IActionResult> CreateNewTicket([FromBody] SendTicketDto model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.SenderEmail);

            if (user is null) return BadRequest();
            
            var ticket = new Ticket
            {
                TicketName = model.TicketName,
                TicketContent = model.TicketContent,
                SenderName = user.UserName,
                IsAnswered = false,
                CreateTime = DateTime.Now,
                UserId = user.Id
            };

            await _context.Ticket.AddAsync(ticket);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.Group("Сотрудник поддержки")
                .ReceiveTicket(ticket.TicketName, ticket.TicketContent, ticket.Id, user.UserName, ticket.CreateTime);

            return Ok();
        }
        else
        {
            return BadRequest();
        }
    }

    [HttpGet("{email}/usertickets")]
    public async Task<IActionResult> GetUserTickets(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null) return BadRequest();

        var tickets = await _context.Ticket.Where(x => x.UserId == user.Id)
            .OrderBy(d => d.CreateTime)
            .Select(t => new TicketsSentByUserDto
            {
                TicketContent = t.TicketContent,
                TicketName = t.TicketName
            }).ToListAsync();

        return Ok(tickets);
    }

    // Сделать путь в httpget и сам метод
    [HttpGet("{email}/GetSupportAnswer")]
    public async Task<IActionResult> GetSupportAnswers(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage).ToList();

            return BadRequest(new ErrorDto
            {
                Errors = errors
            });
        }
        
        // переделать Dto на сервере и на клиенте
        var tickets = await _context.Ticket.Where(x => x.UserId == user.Id && x.IsAnswered)
            .OrderBy(d => d.CreateTime)
            .SelectMany(t => t.Answers.Select(a => new GetSupportAnswerDto
            {
                Id = t.Id,
                SupportName = a.SupportName,
                TicketName = t.TicketName,
                TicketContent = t.TicketContent
            }))
            .ToListAsync();

        return Ok(tickets);
    }

    [HttpPost("readTicket")]
    public async Task<IActionResult> ReadTicket([FromBody] ReadTicketDto model)
    {
        var ticket = await _context.Ticket.FirstOrDefaultAsync(x => x.Id == model.Id);

        if (ticket is null) return Ok();

        var answer = await _context.TicketAnswer.FirstOrDefaultAsync(x => x.TicketId == model.Id);

        if (answer is not null)
        {
            _context.TicketAnswer.Remove(answer);
        }
        
        _context.Ticket.Remove(ticket);
        await _context.SaveChangesAsync();

        return Ok();
    }
}