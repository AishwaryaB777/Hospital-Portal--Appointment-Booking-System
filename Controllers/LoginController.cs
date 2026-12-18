using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreProjectHospital.Controllers
{
    public class LoginController : Controller
    {
        HospitalDB db = new HospitalDB();

        // Login page
        public IActionResult PageLoad()
        {
            return View();
        }

        // Check login credentials
        [HttpPost]
        public IActionResult ButtonClick(Login ob)
        {
            string role = db.GetLoginRole(ob);

            if (role == "Patient")
            {
                HttpContext.Session.SetInt32("PId", db.GetRegId(ob.LUsername, ob.LPassword));
                return RedirectToAction("PageLoad", "PatientHomePage");
            }
            else if (role == "Doctor")
            {
                HttpContext.Session.SetInt32("DId", db.GetRegId(ob.LUsername, ob.LPassword));
                return RedirectToAction("PageLoad", "DoctorHomePage");
            }
            else if (role == "Admin")
            {
                return RedirectToAction("PageLoad", "AdminHomePage");
            }
            else
            {
                ViewBag.message = "Invalid Username or Password";
                return View("PageLoad", ob);
            }
        }
    }
}