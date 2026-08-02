using System.ComponentModel.DataAnnotations;

namespace POS.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }

        [Required]
        public string SupplierName { get; set; }

        [Required]
        public string ContactPerson { get; set; }

        public int Phone { get; set; }

        [Required]
        public string Address { get; set; }
    }
}