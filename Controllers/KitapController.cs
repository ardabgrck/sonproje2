using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sonproje.Data;
using sonproje.Models;

namespace sonproje.Controllers
{
    public class KitapController : Controller
    {
        private readonly AppDbContext _context;

        public KitapController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Eğer DB boşsa Controller üzerinden türleri ekliyoruz
            if (!_context.Kategoriler.Any())
            {
                var turler = new List<Kategori>
                {
                    new Kategori { Ad = "Roman" },
                    new Kategori { Ad = "Tarih" },
                    new Kategori { Ad = "Bilim Kurgu" },
                    new Kategori { Ad = "Çocuk" }
                };

                _context.Kategoriler.AddRange(turler);
                _context.SaveChanges();
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            var kitaplar = _context.Kitaplar.Include(k => k.Kategori).ToList();
            return View(kitaplar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int KategoriId, string Ad, string Yazar, int sayfaSayisi)
        {
            var kategori = _context.Kategoriler.Find(KategoriId);
            if (kategori == null)
            {
                ModelState.AddModelError("Kategori", "Kategori seçmelisiniz.");
                ViewBag.Kategoriler = _context.Kategoriler.ToList();
                var kitaplar = _context.Kitaplar.Include(k => k.Kategori).ToList();
                return View("Index", kitaplar);
            }

            var kitap = new Kitap
            {
                Ad = Ad,
                Yazar = Yazar,
                sayfaSayisi = sayfaSayisi,
                Kategori = kategori
            };

            _context.Kitaplar.Add(kitap);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var kitap = _context.Kitaplar.Find(id);
            if (kitap != null)
            {
                _context.Kitaplar.Remove(kitap);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}