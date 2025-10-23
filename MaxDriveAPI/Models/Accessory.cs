using System.ComponentModel.DataAnnotations;

namespace MaxDriveAPI.Models
{
    public class Accessory
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = "";
        [StringLength(300)]
        public string Description { get; set; } = "";
        [Range(0,99999)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
