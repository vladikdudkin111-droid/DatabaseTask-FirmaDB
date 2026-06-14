using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class AssetLoan
    {
        [Key]
        public int LoanId { get; set; }

        public int AssetId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public DateTime ActualReturnDate { get; set; }
    }
}