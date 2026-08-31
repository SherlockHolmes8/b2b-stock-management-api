using System.ComponentModel.DataAnnotations;

namespace B2BManager.MVC.Models
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "Şirket ID alanı zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir Şirket ID giriniz.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Ürün ID alanı zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir Ürün ID giriniz.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Sipariş adedi zorunludur.")]
        [Range(1, 10000, ErrorMessage = "Sipariş adedi 1 ile 10.000 arasında olmalıdır.")]
        public int Quantity { get; set; }
    }
}