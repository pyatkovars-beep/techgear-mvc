using System.ComponentModel.DataAnnotations;

namespace Ghjtrn_yf_dnjhybr.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название товара")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Бренд")]
        public string Brand { get; set; } = string.Empty;

        [Range(1, 1000000, ErrorMessage = "Цена должна быть больше 0")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Range(0, 100000, ErrorMessage = "Количество не может быть отрицательным")]
        [Display(Name = "Остаток")]
        public int Stock { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}