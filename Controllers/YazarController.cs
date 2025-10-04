using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Models;

namespace MiniLibrary.Controllers
{
    public class YazarController : Controller
    {
        HssLibraryContext db = new HssLibraryContext();

        public IActionResult Index()
        {
            return View(db.Yazarlars.ToList());
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Yazarlar yazar)
        {
            if (yazar.YazarAdi != "" && yazar.YazarSoyadi != "")
            {
                // kaydedilecek modeli hazırla +++

                // tabloya ekle +++
                db.Yazarlars.Add(yazar);

                // tabloyu kaydet
                return db.SaveChanges() > 0 ? RedirectToAction("Index") : View();
            }

            return View();
        }
    }
}
