using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class AccessRole
    {
        [Key]
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }
    }
}