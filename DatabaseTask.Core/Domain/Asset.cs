using System.ComponentModel.DataAnnotations;

namespace DatabaseTask.Core.Domain
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }

        public string AssetName { get; set; }

        public string AssetDescription { get; set; }

        public string SerialNumber { get; set; }

        public DateTime PurchaseDate { get; set; }

        public string Status { get; set; }
    }
}