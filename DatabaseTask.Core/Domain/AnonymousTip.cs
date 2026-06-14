using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class AnonymousTip
    {
        [Key]
        public int TipId { get; set; }

        public string Message { get; set; }

        public DateTime SubmittedDate { get; set; }

        public string Status { get; set; }
    }
}