using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeLeaveManagement.API.Data;
using System.Linq;
using EmployeeLeaveManagement.API.DTOs;
using EmployeeLeaveManagement.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
namespace EmployeeLeaveManagement.API.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Test()
        {
            return Ok("Api is working");
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = dto.password,
                Role = dto.Role
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok("User Registered Successfully");
        }

        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(
                u => u.Email == dto.Email &&
                u.PasswordHash == dto.Password);

            if (user == null)
            {
                return BadRequest("Invalid Email or Password");
            }

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("ThisIsMySuperSecretKeyForJwtAuthentication12345"));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "EmployeeLeaveManagementAPI",
                audience: "EmployeeLeaveManagementAPI",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(tokenString);
        }
        [HttpPost("applyleave")]
        public IActionResult ApplyLeave(ApplyLeaveDto dto)
        {
            var leaveRequest = new LeaveRequest
            {
                UserId = dto.UserId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason,
                Status = "Pending"
            };
            _context.LeaveRequests.Add(leaveRequest);
            _context.SaveChanges();
            return Ok("Leave Applied Successfully");
        }
        [Authorize]
        [HttpGet("leaverequest")]
        public IActionResult GetLeaveRequests()
        {
            var leaveRequests = _context.LeaveRequests.ToList();
            return Ok(leaveRequests);
        }

        [HttpPut("approveleave/{id}")]
        public IActionResult ApproveLeave(int id)
        {
            var leaveRequest = _context.LeaveRequests.FirstOrDefault(
                l => l.LeaveRequestId == id);

            if(leaveRequest == null)
            {
                return NotFound("Leave Request Not Found");
            }
            leaveRequest.Status = "Approved";
            _context.SaveChanges();
            return Ok("Leave Approved Successfully");
        }

        [HttpPut("rejectleave/{id}")]
        public IActionResult RejectLeave(int id)
        {
            var  leaveRequest = _context.LeaveRequests.FirstOrDefault(
                l => l.LeaveRequestId == id);
            if(leaveRequest == null)
            {
                return NotFound("Leave request not found");
            }

            leaveRequest.Status = "Rejected";
            _context.SaveChanges();
            return Ok("Leave Rejected Successfully");
        }
        
    }
}
    