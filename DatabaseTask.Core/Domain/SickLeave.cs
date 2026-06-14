using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class SickLeave
    {
        [Key]
        public int SickLeaveId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }

        public int ApprovedBy { get; set; }
    }
}