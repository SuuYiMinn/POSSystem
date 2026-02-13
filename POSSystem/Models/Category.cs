using System.ComponentModel.DataAnnotations;

namespace POSSystem.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
       
        public string Name { get; set; }

        public bool IsActive { get; set; }

        // Navigation property
        public ICollection<Product>? Products { get; set; }
    }
}
