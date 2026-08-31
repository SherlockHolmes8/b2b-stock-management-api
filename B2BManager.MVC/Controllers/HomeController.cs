using Microsoft.AspNetCore.Mvc;
using B2BManager.MVC.Models;
using System.Text.Json;
using System.Text;

namespace B2BManager.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // HttpClient'ý Dependency Injection ile içeri alýyoruz
        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Sayfa ilk açýldýðýnda çalýþacak metot (Örnek verilerle formu dolduruyoruz)
        public IActionResult Index()
        {
            return View(new OrderViewModel { CompanyId = 1, ProductId = 1, Quantity = 1 });
        }
        public IActionResult Privacy()
        {
            return View();
        }


        // Formdaki "Sipariþi Tamamla" butonuna basýldýðýnda çalýþacak metot
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Lütfen formdaki tüm alanlarý kurallara uygun doldurunuz!";
                return RedirectToAction("Index");
            }
            var client = _httpClientFactory.CreateClient();

            // 1. Gelen modeli JSON formatýna çevir
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            // 2. API'nin adresine POST isteði at
            var response = await client.PostAsync("https://localhost:7138/api/Orders/create-order", content);

            // 3. API'den dönen cevabý oku ve ekrana yansýtmak üzere TempData'ya at
            if (response.IsSuccessStatusCode)
            {
                var resultMessage = await response.Content.ReadAsStringAsync();
                TempData["SuccessMessage"] = resultMessage; // "Sipariþ baþarýlý..." veya "Yetersiz stok..." mesajý buraya gelecek
            }
            else
            {
                TempData["ErrorMessage"] = "API ile iletiþim kurulamadý.";
            }

            // Ýþlem bitince ana sayfaya geri dön
            return RedirectToAction("Index");
        }
    }
}