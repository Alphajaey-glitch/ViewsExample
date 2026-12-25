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
            
            return View(people);
        }
        [Route("/details/{name}")]
        public IActionResult Details(string? name)
        {
            if (name == null)
            {
                return Content("Name can't be null");
            }
            List<Person> people = new List<Person>()
            {
                new Person(){ Name = "John", DateOfBirth = DateTime.Parse("2000-07-01"), PersonGender = Gender.Male },
                new Person(){ Name = "Linda", DateOfBirth = DateTime.Parse("2005-05-06"), PersonGender = Gender.Female },
                new Person(){ Name = "Susan", DateOfBirth = DateTime.Parse("2007-12-31"), PersonGender = Gender.Other }

            };
            var person = people.Where(p => p.Name == name).FirstOrDefault();

            return View(person);
        }
        [Route("/person-with-product")]
        public IActionResult PersonWithProduct()
        {
            Person person = new Person()
            {
                Name = "Sara",
                PersonGender = Gender.Female,
                DateOfBirth = Convert.ToDateTime("2004-07-01")
            };
            Product product = new Product()
            {
                ProductId = 1,
                ProductName = "Air Conditioner"
            };

            PersonAndProductWrapper personAndProductWrapper = new PersonAndProductWrapper()
            {
                PersonData = person,
                ProductData = product
            };
            return View(personAndProductWrapper);
        }
        [Route("home/all-products")]
        public IActionResult All()
        {
            ViewBag.Title = "All Products";
            return View();
        }
    }
}
 