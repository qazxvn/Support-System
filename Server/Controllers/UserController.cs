using ClassLibrary1.Auth;
using ClassLibrary1.ResponsesDto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Server.Hubs;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IHubContext<ChatHub, IChatHub> _hubContext;

    public UserController(UserManager<User> userManager, IHubContext<ChatHub, IChatHub> hubContext)
    {
        _hubContext = hubContext;
        _userManager = userManager;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        if (ModelState.IsValid)
        {
            var isAnEmail = await _userManager.FindByEmailAsync(model.Email);

            if (isAnEmail is not null) return BadRequest();
            
            User user = new User
            {
                Email = model.Email,
                UserName = model.UserName,
                Role = model.Role
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            
            if (result.Succeeded)
            {
                await _hubContext.Clients.Group("Модератор")
                    .ReceiveNewSupport(model.UserName, user.Id);
                
                return Ok(new RegisterResponseDto(model.Role));
            }
            else
            {
                return BadRequest();
            }
        }
        else
        {
            return BadRequest();
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null) return BadRequest();

            var result = await _userManager.CheckPasswordAsync(user, model.Password);

            if (result)
            {
                return Ok(new LoginResponseDto(user.Role));
            }
            else
            {
                return BadRequest();
            }
        }
        else
        {
            return BadRequest();
        }
    }
}