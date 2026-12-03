using Microsoft.AspNetCore.Mvc;
using mvctry1.Models;

//using mvctry1.Models;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace mvctry1.Controllers
{
    public class HomeController : Controller
    {
        CustomerDBContext db = new CustomerDBContext();
        public IActionResult Index()
        {
            return View(db.customersList.ToList());
        }

        public IActionResult SignUp()
        {
            return View();
        }

        public IActionResult DeleteCustomers()
        {
            return View();
        }

        public IActionResult EditCustomerInfo(int? Id)
        {
            Customers e = db.customersList.Find(Id);

            return View(e);
        }

        public IActionResult EditCustomerInfos(Customers c)
        {
            Customers e = db.customersList.Find(c.Id);
            e.Name = c.Name;
            e.Email = c.Email;
            e.Number = e.Number;


            db.SaveChanges();
            return Redirect("/Home/Index");
        }

        public IActionResult DeleteCustomer(int Id)

        {
            Customers del = new Customers() { Id = Id };
           if(db.customersList.Contains(del))
            {
                db.customersList.Remove(del);
                db.SaveChanges();
                Console.WriteLine($"ID of customer {Id} is delete ");

            }
            else
            {
                Console.WriteLine("object is not found");
            }

             return Redirect("/Home/Index");
        }

        public IActionResult SaveCustomer(Customers c)
             {
           // CustomerDBContext db = new CustomerDBContext();
            db.customersList.Add(c);
            Console.WriteLine("customer is added to list");
            db.SaveChanges();
            Console.WriteLine("customer is added to database");

            return Redirect("/Home/Index");
        }

    }
}
