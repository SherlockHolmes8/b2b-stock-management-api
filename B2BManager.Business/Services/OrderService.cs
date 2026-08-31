using B2BManager.Core.DTOs;
using B2BManager.Core.Entities;
using B2BManager.Data;

namespace B2BManager.Business.Services
{
    public class OrderService
    {
        private readonly B2BDbContext _context;

        // Dependency Injection (Bağımlılık Enjeksiyonu) ile DbContext'i alıyoruz
        public OrderService(B2BDbContext context)
        {
            _context = context;
        }

        public string CreateOrder(OrderCreateDto model)
        {
            // 1. ŞİRKET KONTROLÜ (Bunu ekliyoruz)
            var companyExists = _context.Companies.Any(c => c.Id == model.CompanyId);
            if (!companyExists) return "Hata: Girilen Şirket ID sistemde bulunamadı!";

            // 2. Ürünü bul
            var product = _context.Products.FirstOrDefault(p => p.Id == model.ProductId);
            if (product == null) return "Ürün bulunamadı.";

            // 3. Stok kontrolü yap
            if (product.StockQuantity < model.Quantity)
                return $"Yetersiz stok. Mevcut stok: {product.StockQuantity}";

            // 4. Siparişi oluştur
            var newOrder = new Order
            {
                CompanyId = model.CompanyId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Onaylandi,
                TotalAmount = product.Price * model.Quantity,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = model.ProductId,
                        Quantity = model.Quantity,
                        UnitPrice = product.Price
                    }
                }
            };

            // 4. Stoğu düş ve veritabanına kaydet
            product.StockQuantity -= model.Quantity;
            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            return "Sipariş başarıyla oluşturuldu ve stok güncellendi.";
        }
    }
}