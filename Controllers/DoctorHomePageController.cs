using ASPCoreProjectHospital.Hubs;
using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;

namespace ASPCoreProjectHospital.Controllers
{
    public class DoctorHomePageController : Controller
    {
        HospitalDB dob = new HospitalDB();
        private readonly IHubContext<AppointmentHub> _hub;

        public DoctorHomePageController(IHubContext<AppointmentHub> hub)
        {
            _hub = hub;
        }

        // the doctor id saved in the session when the doctor logged in
        int DId => HttpContext.Session.GetInt32("DId") ?? 0;

        // runs before every action: not logged in as a doctor -> back to login
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetInt32("DId") == null)
                context.Result = RedirectToAction("PageLoad", "Login");   // change to your login page
            base.OnActionExecuting(context);
        }

        // ---------- Home ----------
        public IActionResult PageLoad()
        {
            ViewBag.DoctorName = dob.GetDoctorHeader(DId).Name;
            return View();
        }

        // the page calls this (on load, on date change, and whenever SignalR says something changed)
        public IActionResult AppointmentsJson(DateTime date)
        {
            return Json(dob.GetAppointments(DId, date));
        }

        // ---------- One patient / consultation ----------
        public IActionResult Consult(int id)
        {
            var model = dob.GetConsultPage(id, DId);
            if (model == null) return RedirectToAction("PageLoad");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveConsultation(ConsultPage form)
        {
            string? error = null;

            if (string.IsNullOrWhiteSpace(form.Diagnosis)) error = "Diagnosis is required.";
            else if (form.Diagnosis.Length > 500 || (form.Notes?.Length ?? 0) > 1000 || (form.Prescription?.Length ?? 0) > 1000)
                error = "Text is too long (diagnosis 500, notes 1000, prescription 1000 characters).";
            else if (form.FollowUpDate != null && form.FollowUpDate.Value.Date < DateTime.Today)
                error = "Follow-up date cannot be in the past.";
            else
            {
                string result = dob.SaveConsultation(form, DId);
                if (result == "Saved")
                {
                    await _hub.Clients.Group($"doctor-{DId}").SendAsync("AppointmentsChanged");
                    TempData["Success"] = "Consultation saved";
                    return RedirectToAction("Consult", new { id = form.AppointmentId });
                }
                error = result;
            }

            // show the page again with what the doctor typed, so nothing is lost
            var model = dob.GetConsultPage(form.AppointmentId, DId);
            if (model == null) return RedirectToAction("PageLoad");
            model.Diagnosis = form.Diagnosis;
            model.Notes = form.Notes;
            model.Prescription = form.Prescription;
            model.FollowUpDate = form.FollowUpDate;
            ViewBag.Error = error;
            return View("Consult", model);
        }

        // ---------- Username and password ----------
        [HttpGet]
        public IActionResult Account()
        {
            return View(new ChangeLogin { NewUsername = dob.GetDoctorHeader(DId).Username });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Account(ChangeLogin m)
        {
            m.NewUsername = m.NewUsername?.Trim();
            string? error = null;

            if (string.IsNullOrEmpty(m.CurrentPassword)) error = "Enter your current password.";
            else if (string.IsNullOrEmpty(m.NewUsername) || m.NewUsername.Length < 3) error = "Username must be at least 3 characters.";
            else if (string.IsNullOrEmpty(m.NewPassword) || m.NewPassword.Length < 6) error = "New password must be at least 6 characters.";
            else if (m.NewPassword != m.ConfirmPassword) error = "The two new passwords do not match.";
            else
            {
                string result = dob.ChangeDoctorLogin(DId, m);
                if (result == "Saved")
                {
                    TempData["Success"] = "Username and password updated";
                    return RedirectToAction("Account");
                }
                error = result;
            }
            ViewBag.Error = error;
            return View(new ChangeLogin { NewUsername = m.NewUsername });
        }
        public async Task<IActionResult> TestBooking(int pid, int tid)
        {
            string result = dob.BookAppointment(pid, DId, tid, "Test booking");
            if (result == "Booked")
                await _hub.Clients.Group($"doctor-{DId}").SendAsync("AppointmentsChanged");
            return Content(result);
        }
    }
}