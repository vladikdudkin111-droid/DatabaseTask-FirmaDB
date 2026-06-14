using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class EmployeeAccess
    {
        [Key]
        public int EmployeeAccessId { get; set; }

        public int EmployeeId { get; set; }

        public int RoleId { get; set; }

        public DateTime GrantedDate { get; set; }
    }
}