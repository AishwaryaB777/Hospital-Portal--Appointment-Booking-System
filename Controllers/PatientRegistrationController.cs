using Microsoft.AspNetCore.Mvc;
using ASPCoreProjectHospital.Models;
namespace ASPCoreProjectHospital.Controllers
{
    public class PatientRegistrationController : Controller
    {
        HospitalDB dob = new HospitalDB();
        public IActionResult PageLoad()
        {
            return View();
        }
        public IActionResult ButtonClick(PatientRegistration ob)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string resp = dob.Patient_Registration(ob);
                    TempData["msg"] = resp;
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
