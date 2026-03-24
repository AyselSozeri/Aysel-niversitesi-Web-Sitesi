using Microsoft.AspNetCore.Mvc;

namespace AyselUniversitesi.Controllers
{
    public class AcademicController : Controller
    {
        public IActionResult DisHekimligi() => View();
        public IActionResult Hemsirelik() => View();
        public IActionResult Fizyoterapi() => View();
        public IActionResult SaglikYonetimi() => View();
        
        public IActionResult YazilimMuhendisligi() => View();
        public IActionResult BilgisayarMuhendisligi() => View();
        public IActionResult EndustriMuhendisligi() => View();
        
        public IActionResult HazirlikProgramlari() => View();
        public IActionResult Enstituler() => View();
        public IActionResult Yuksekokullar() => View();
    }
}
