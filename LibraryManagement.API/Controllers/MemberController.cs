using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public IActionResult GetAllMembers()
        {
            try{
                var members = _memberService.GetAllMembers();
                return Ok(members);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            try{
                 var member = _memberService.GetMemberByIdAsync(id);
                if (member == null)
                    return NotFound(new { message = "Member not found" });
                return Ok(member);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult AddMember(AddMemberRequest member)
        {
            try{
                if (member == null)
                    return BadRequest(new { message = "Member is null" });
                _memberService.AddMember(member);
                return Created("", new { message = "Member added successfully" });
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            
        }
    }
}