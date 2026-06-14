using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class Request
    {
        [Key]
        public int RequestId { get; set; }

        public int EmployeeId { get; set; }

        public string RequestType { get; set; }

        public string Description { get; set; }

        public DateTime SubmittedDate { get; set; }

        public string Status { get; set; }
    }
}