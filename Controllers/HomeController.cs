using Microsoft.AspNetCore.Mvc;
using ViewsExample.Models;

namespace ViewsExample.Controllers
{
    [Controller]
    public class HomeController : Controller
    {
        [Route("/home")]
        [Route("/")]
        public IActionResult Index()
        {
            ViewData["appTitle"] = "Asp.Net Core Demo App";

            List<Person> people = new List<Person>()
            {
                new Person(){ Name = "John", DateOfBirth = DateTime.Parse("2000-07-01"), PersonGender = Gender.Male },
                new Person(){ Name = "Linda", DateOfBirth = DateTime.Parse("2005-05-06"), PersonGender = Gender.Female },
                new Person(){ Name = "Susan", DateOfBirth = DateTime.Parse("2007-12-31"), PersonGender = Gender.Other }

            };
            ViewData["people"] = people;
            return View();
        }
    }
}
 