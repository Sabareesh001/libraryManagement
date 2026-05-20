using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>
/// API controller for managing members.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IService<Member> _memberService;

    public MembersController(IService<Member> memberService)
    {
        _memberService = memberService;
    }

    /// <summary>
    /// Gets all members.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllMembers()
    {
        var members = await _memberService.GetAllAsync();
        return Ok(members);
    }

    /// <summary>
    /// Gets a member by ID. Returns 404 if not found.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMemberById(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        return Ok(member);
    }

    /// <summary>
    /// Adds a new member. Validates business rules.
    /// Returns 400 if validation fails, 201 if successful.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddMember([FromBody] Member member)
    {
        await _memberService.AddAsync(member);
        return CreatedAtAction(nameof(GetMemberById), new { id = member.MemberId }, member);
    }
}