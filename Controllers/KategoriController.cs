using Microsoft.AspNetCore.Mvc;
using sonproje.Data;
using sonproje.Models;
using System.Linq;

namespace sonproje.Controllers
{
    public class KategoriController : Controller
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Kategori
        public IActionResult Index()
{
    var kategoriler = _context.Kategoriler
        .AsEnumerable() // EF Core’dan veriyi hafızaya alıyoruz
        .Select(k =>
        {
            // Hatalı veya null tarihleri güvenli şekilde değiştir
            if (!k.OlusturmaTarihi.HasValue)
                k.OlusturmaTarihi = null; // opsiyonel

            if (!k.GuncellemeTarihi.HasValue)
                k.GuncellemeTarihi = null; // opsiyonel

            return k;
        })
        .ToList();

    return View(kategoriler);
}
        // GET: Kategori/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Kategori/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Kategori kategori)
        {
            if (ModelState.IsValid)
            {
                if (kategori.OlusturmaTarihi == null)
                    kategori.OlusturmaTarihi = null; // opsiyonel

                _context.Kategoriler.Add(kategori);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(kategori);
        }

        // GET: Kategori/Edit/5
        public IActionResult Edit(int id)
        {
            var kategori = _context.Kategoriler.Find(id);
            if (kategori == null) return NotFound();
            return View(kategori);
        }

        // POST: Kategori/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Kategori kategori)
        {
            if (ModelState.IsValid)
            {
                if (kategori.GuncellemeTarihi == null)
                    kategori.GuncellemeTarihi = null; // opsiyonel

                _context.Kategoriler.Update(kategori);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(kategori);
        }

        // GET: Kategori/Delete/5
        public IActionResult Delete(int id)
        {
            var kategori = _context.Kategoriler.Find(id);
            if (kategori != null)
            {
                _context.Kategoriler.Remove(kategori);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}