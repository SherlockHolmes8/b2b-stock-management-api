using B2BManager.Business.Services;
using B2BManager.Core.DTOs;
using B2BManager.Core.Entities;
using B2BManager.Data;
using Microsoft.AspNetCore.Mvc;

namespace B2BManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly B2BDbContext _context;

        // Dependency Injection ile yazdığımız servisi ve veritabanını çağırıyoruz
        public OrdersController(OrderService orderService, B2BDbContext context)
        {
            _orderService = orderService;
            _context = context;
        }

        // Test için hızlıca veri ekleme metodu (Siparişi test edebilmek için önce elimizde ürün olmalı)
        [HttpPost("add-dummy-data")]
        public IActionResult AddDummyData()
        {
            if (!_context.Companies.Any())
            {
                _context.Companies.Add(new Company { Name = "Belsoft Test AŞ", TaxNumber = "123456789", IsActive = true });
                _context.Products.Add(new Product { Name = "Test Yazılım Paketi", SKU = "BLS-01", Price = 5000, StockQuantity = 10 });
                _context.SaveChanges();
                return Ok("Test şirketi ve ürünü eklendi. (Artık CompanyId: 1 ve ProductId: 1 olarak sipariş girebilirsin)");
            }
            return Ok("Veriler zaten mevcut.");
        }

        // Asıl Sipariş Oluşturma Uç Noktamız
        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] OrderCreateDto model)
        {
            var result = _orderService.CreateOrder(model);
            return Ok(result);
        }
    }
}