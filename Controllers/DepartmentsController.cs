using AyselUniversitesi.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AyselUniversitesi.Controllers
{
    public class DepartmentsController : Controller
    {
        // Şimdilik basit: Hafızada duran örnek bölümler
        private static readonly List<Department> _departments = new()
        {
            new Department
            {
                Id = 1,
                Name = "Diş Hekimliği",
                Faculty = "Diş Hekimliği Fakültesi",
                Description = "Teorik ve klinik uygulamalarla güçlü bir diş hekimliği eğitimi."
            },
            new Department
            {
                Id = 2,
                Name = "Hemşirelik",
                Faculty = "Sağlık Bilimleri Fakültesi",
                Description = "Hasta bakımında bilimsel ve etik temelli eğitim."
            },
            new Department
            {
                Id = 3,
                Name = "Fizyoterapi ve Rehabilitasyon",
                Faculty = "Sağlık Bilimleri Fakültesi",
                Description = "Hareket ve fonksiyon bozukluklarının tedavisine yönelik eğitim."
            },
            new Department
            {
                Id = 4,
                Name = "Yazılım Mühendisliği",
                Faculty = "Mühendislik ve Doğa Bilimleri Fakültesi",
                Description = "Modern yazılım geliştirme tekniklerine odaklı mühendislik programı."
            }
        };

        // /Departments veya /Departments?q=...
        public IActionResult Index(string q)
        {
            var query = q?.Trim() ?? string.Empty;

            var result = string.IsNullOrEmpty(query)
                ? _departments
                : _departments
                    .Where(d =>
                        d.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        d.Faculty.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            ViewBag.Query = query;
            return View(result);
        }
    }
}
