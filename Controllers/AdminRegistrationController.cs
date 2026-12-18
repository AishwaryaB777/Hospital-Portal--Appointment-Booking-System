using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreProjectHospital.Controllers
{
    public class AdminRegistrationController : Controller
    {
        HospitalDB dob = new HospitalDB();
        public IActionResult PageLoad()
        {
            return View();
        }
        public IActionResult ButtonClick(AdminRegistration ob)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string resp = dob.Admin_Registration(ob);

                    if (resp == "Successfully Registered")
                    {
                        return RedirectToAction("PageLoad", "AdminHomePage");
                    }
                    else
                    {
                        TempData["msg"] = resp;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View("PageLoad");
        }
    }
}
