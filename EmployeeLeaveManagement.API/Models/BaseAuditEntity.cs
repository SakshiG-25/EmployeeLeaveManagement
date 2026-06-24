namespace EmployeeLeaveManagement.API.Models
{
    public abstract class BaseAuditEntity
    {
        public DateTime CreatedDate {  get; set; }

        public DateTime UpdatedDate {  get; set; }

    }
}
