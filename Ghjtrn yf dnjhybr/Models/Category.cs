using System.ComponentModel.DataAnnotations;

namespace Ghjtrn_yf_dnjhybr.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название категории")]
        [Display(Name = "Категория")]
        public string Name { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();
    }
}