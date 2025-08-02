using Microsoft.AspNetCore.Mvc;
using PRG4_M3_P1_003.Models;
using PRG4_M3_P1_003.Models;

namespace PRG4_M3_P1_003.Controllers
{
    public class AnggotaController : Controller
    {
        private static List<Anggota> anggota = InitializeData();
        private static List<Anggota> InitializeData()
        {
            List<Anggota> initialData = new List<Anggota>
            {
                new Anggota
                {
                    id=1,
                    nama="Paduka",
                    umur="19",
                    no="081210641167",
                    alamat="Bekasi"
                },
                new Anggota
                {
                    id=2,
                    nama="Kanjeng Roro",
                    umur="20",
                    no="0812345684812",
                    alamat="Bekasi"
                }
            };
            return initialData;
        }
        public IActionResult Index()
        {
            List<Anggota> anggotaList = anggota.ToList();
            return View(anggotaList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Anggota anggotaku)
        {
            if (ModelState.IsValid)
            {
                int new_id = 1;
                while (anggota.Any(b => b.id == new_id))
                {
                    new_id++;
                }
                anggotaku.id = new_id;
                anggota.Add(anggotaku);

                TempData["SuccessMessage"] = "Data Berhasil Ditambahkan";
                return RedirectToAction("Index");
            }
            return View(anggotaku);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var response = new { success = false, message = "Gagal menghapus anggota." };

            try
            {
                var ang = anggota.FirstOrDefault(b => b.id == id);
                if (ang != null)
                {
                    anggota.Remove(ang);
                    response = new { success = true, message = "Anggota berhasil dihapus." };
                }
                else
                {
                    response = new { success = false, message = "Anggota tidak ditemukan." };
                }
            }
            catch (Exception ex)
            {
                response = new { success = false, message = ex.Message };
            }
            return Json(response);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Anggota ang = anggota.FirstOrDefault(a => a.id == id);
            if (ang == null)
            {
                return NotFound();
            }
            return View(ang);
        }
        [HttpPost]
        public IActionResult Edit(Anggota angg)
        {
            if (ModelState.IsValid)
            {
                Anggota newAng = anggota.FirstOrDefault(a => a.id == angg.id);

                if (newAng == null)
                {
                    return NotFound();
                }
                newAng.nama = angg.nama;
                newAng.umur = angg.umur;
                newAng.no = angg.no;
                newAng.alamat = angg.alamat;

                TempData["SuccessMessage"] = "Anggota berhasil diupdate.";
                return RedirectToAction("Index");
            }
            return View(angg);
        }
    }
}
