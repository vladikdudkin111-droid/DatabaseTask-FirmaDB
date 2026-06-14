using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class JobTitle
    {
        [Key]
        public int JobTitleId { get; set; }

        public string TitleName { get; set; }

        public string Description { get; set; }

        public decimal BaseSalary { get; set; }
    }
}