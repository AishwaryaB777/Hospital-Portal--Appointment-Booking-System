using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASPCoreProjectHospital.Controllers
{
    public class DoctorRegistrationController : Controller
    {
        HospitalDB dob = new HospitalDB();

        private readonly IWebHostEnvironment _environment;

        public DoctorRegistrationController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IActionResult PageLoad()
        {
            ViewBag.Departments = dob.GetDepartments();
            return View();
        }

        [HttpPost]
        public IActionResult ButtonClick(DoctorRegistration ob)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Photo Upload
                    if (ob.PhotoFile != null)
                    {
                        string folder = Path.Combine(
                            _environment.WebRootPath, "DoctorPhoto");

                        if (!Directory.Exists(folder))
                        {
                            Directory.CreateDirectory(folder);
                        }

                        string filename = Guid.NewGuid().ToString()
                            + Path.GetExtension(ob.PhotoFile.FileName);

                        string filepath = Path.Combine(folder, filename);

                        using (var stream = new FileStream(filepath, FileMode.Create))
                        {
                            ob.PhotoFile.CopyTo(stream);
                        }

                        ob.DPhoto = filename;
                    }

                    string resp = dob.Doctor_Registration(ob);

                    if (resp == "Successfully Registered")
                    {
                        return RedirectToAction("PageLoad", "AdminHomePage");
                    }
                    else
                    {
                        ViewBag.message = resp;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = ex.Message;
            }

            ViewBag.Departments = dob.GetDepartments();   
            return View("PageLoad", ob);
        }
    }
}