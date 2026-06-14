using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class HealthCheck
    {
        [Key]
        public int HealthCheckId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime CheckDate { get; set; }

        public string Result { get; set; }

        public DateTime NextCheckDate { get; set; }
    }
}