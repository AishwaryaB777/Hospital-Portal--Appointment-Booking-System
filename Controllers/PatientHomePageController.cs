using ASPCoreProjectHospital.Hubs;
using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;

namespace ASPCoreProjectHospital.Controllers
{
    public class PatientHomePageController : Controller
    {
        HospitalDB dob = new HospitalDB();
        private readonly IHubContext<AppointmentHub> _hub;

        public PatientHomePageController(IHubContext<AppointmentHub> hub)
        {
            _hub = hub;
        }

        int PId => HttpContext.Session.GetInt32("PId") ?? 0;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetInt32("PId") == null)
                context.Result = RedirectToAction("PageLoad", "Login");
            base.OnActionExecuting(context);
        }

        // ---------- My appointments ----------
        public IActionResult PageLoad()
        {
            ViewBag.PatientName = dob.GetPatientName(PId);
            return View();
        }

        public IActionResult AppointmentsJson()
        {
            return Json(dob.GetPatientAppointments(PId));
        }

        public IActionResult ConsultationJson(int id)
        {
            var c = dob.GetMyConsultation(id, PId);
            if (c == null) return NotFound();
            return Json(c);
        }

        // NEW: Returns all doctors grouped with their saved schedule (if any)
        public IActionResult DoctorsAndSchedulesJson()
        {
            var schedules = dob.GetSchedules().ToDictionary(s => s.DId);
            var departments = dob.GetDepartments();
            var result = new List<object>();

            foreach (var dep in departments)
            {
                if (!int.TryParse(dep.Value, out int depId)) continue;

                var doctors = dob.GetDoctorsByDepartment(depId).Doctors;
                foreach (var d in doctors)
                {
                    bool hasSchedule = schedules.TryGetValue(d.DoctorId, out var s);
                    result.Add(new
                    {
                        id = d.DoctorId,
                        name = d.DoctorName,
                        department = dep.Text,
                        qualification = d.Qualification,
                        experience = d.Experience,
                        fee = d.Fee,
                        photo = string.IsNullOrEmpty(d.Photo) ? "default.png" : d.Photo,
                        hasSchedule,
                        startTime = hasSchedule ? s!.StartTime.ToString(@"hh\:mm") : null,
                        endTime = hasSchedule ? s!.EndTime.ToString(@"hh\:mm") : null,
                        breakStart = hasSchedule && s!.BreakStart != null ? s.BreakStart.Value.ToString(@"hh\:mm") : null,
                        breakEnd = hasSchedule && s!.BreakEnd != null ? s.BreakEnd.Value.ToString(@"hh\:mm") : null,
                        slotMinutes = hasSchedule ? s!.SlotMinutes : 0
                    });
                }
            }

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var (result, did) = dob.CancelAppointment(id, PId);
            if (result != "Cancelled") return Json(new { ok = false, message = result });

            await Notify(did);
            return Json(new { ok = true, message = "Appointment cancelled" });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("PageLoad", "Login");
        }

        // ---------- Book an appointment ----------
        public IActionResult Book()
        {
            ViewBag.Departments = dob.GetDepartments();
            return View();
        }

        public IActionResult DoctorsJson(int depId)
        {
            var scheduled = dob.GetSchedules().Select(s => s.DId).ToList();
            var list = dob.GetDoctorsByDepartment(depId).Doctors
                .Where(d => scheduled.Contains(d.DoctorId))
                .Select(d => new
                {
                    id = d.DoctorId,
                    name = d.DoctorName,
                    qualification = d.Qualification,
                    experience = d.Experience,
                    fee = d.Fee,
                    photo = string.IsNullOrEmpty(d.Photo) ? "default.png" : d.Photo
                });
            return Json(list);
        }

        public IActionResult SlotsJson(int did, DateTime date)
        {
            date = date.Date;
            if (date < DateTime.Today || date > DateTime.Today.AddDays(30))
                return Json(new { onLeave = false, slots = new List<object>() });

            bool onLeave = dob.GetLeaves(did).Any(l => l.Date == date);
            var slots = onLeave ? new List<TimeSlot>() : dob.GetSlots(did, date);

            if (date == DateTime.Today)
                slots = slots.Where(s => s.SlotStart > DateTime.Now.TimeOfDay).ToList();

            return Json(new
            {
                onLeave,
                slots = slots.Select(s => new
                {
                    tid = s.TId,
                    start = s.SlotStart.ToString(@"hh\:mm"),
                    end = s.SlotEnd.ToString(@"hh\:mm"),
                    booked = s.IsBooked
                })
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookSlot(int did, int tid, string? reason)
        {
            reason = reason?.Trim();
            if (string.IsNullOrEmpty(reason) || reason.Length > 50)
                return Json(new { ok = false, message = "Enter a reason (up to 50 characters)." });

            string result = dob.BookAppointment(PId, did, tid, reason);
            if (result != "Booked") return Json(new { ok = false, message = result });

            await Notify(did);
            return Json(new { ok = true, message = "Appointment booked" });
        }

        private async Task Notify(int did)
        {
            await _hub.Clients.Group($"doctor-{did}").SendAsync("AppointmentsChanged");
            await _hub.Clients.Group($"patient-{PId}").SendAsync("AppointmentsChanged");
            await _hub.Clients.Group($"watch-{did}").SendAsync("SlotsChanged");
        }
    }
}