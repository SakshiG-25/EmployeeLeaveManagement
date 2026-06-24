using System.Collections.Generic;
namespace EmployeeLeaveManagement.API.Models
{
    public class User : BaseAuditEntity
    {
        public int UserId {  get; set; }

        public string Name {  get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public List<LeaveRequest> LeaveRequests { get; set; } = new();
    }
}
