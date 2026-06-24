namespace EmployeeLeaveManagement.API.Models
{
    public class LeaveRequest : BaseAuditEntity
    {
        public int LeaveRequestId { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public DateTime StartDate {  get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
    }
}