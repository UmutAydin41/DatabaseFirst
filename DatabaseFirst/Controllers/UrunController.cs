using DatabaseFirst.Models;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseFirst.Controllers
{
    public class UrunController : Controller
    {
        private readonly DatabaseFirstDbContext _context;
        public UrunController(DatabaseFirstDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var yeniUrun = new Urun
            {
                UrunAd = "Laptop",
                UrunFiyat = 25000,
                UrunStok = 10
            };
            _context.Uruns.Add(yeniUrun);
            _context.SaveChanges();
            return Content("Ürün Eklendi");
        }
    }
}
