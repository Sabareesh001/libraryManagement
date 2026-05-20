using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IService<Member> _memberService;

    public MembersController(IService<Member> memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllMembers()
    {
        var members = await _memberService.GetAllAsync();
        return Ok(members);
    }   

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMemberById(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member == null)            return NotFound();
        return Ok(member);
    }

    [HttpPost]
    public async Task<IActionResult> AddMember([FromBody] Member member)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        await _memberService.AddAsync(member);
        return CreatedAtAction(nameof(GetMemberById), new { id = member.MemberId }, member);
    }
}