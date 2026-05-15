using Microsoft.AspNetCore.Mvc;
using Segura_Act4.Models;

namespace Segura_Act4.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Student student = new Student()
            {
                Name = "Odracir Rod Ivan T. Segura",
                Age = 21,
                FavoriteColor = "Earthly Color",
                FavoriteFood = "Adobo",
                FavoriteMovie = "Dead Poets Society",
                FavoriteFruit = "Mango"
            };

            return View(student);
        }
    }
}
