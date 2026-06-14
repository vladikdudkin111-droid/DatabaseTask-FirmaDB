using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class Vacation
    {
        [Key]
        public int VacationId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }

        public string Status { get; set; }
    }
}