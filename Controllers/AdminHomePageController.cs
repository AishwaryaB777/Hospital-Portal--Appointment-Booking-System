using ASPCoreProjectHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASPCoreProjectHospital.Controllers
{
    public class AdminHomePageController : Controller
    {
        HospitalDB dob = new HospitalDB();

        public IActionResult PageLoad()
        {
            var model = dob.GetDashboardCounts();
            return View(model);
        }
                public IActionResult Doctors(int id)
        {
            var model = dob.GetDoctorsByDepartmentAdmin(id);
            ViewBag.Schedules = dob.GetSchedules();   
            return View(model);
        }
        public IActionResult AllDoctors()
        {
            var model = dob.GetAllDoctors();
            return View(model);
        }
        public IActionResult AllPatients()
        {
            var model = dob.GetAllPatients();
            return View(model);
        }


        // ---------- Schedule of ONE doctor (opened from the doctor card) ----------
        [HttpGet]
        public IActionResult Schedule(int did, DateTime? date)
        {
            if (did <= 0) return RedirectToAction("AllDoctors");

            var model = dob.GetSchedules().FirstOrDefault(s => s.DId == did)
                        ?? new DoctorSchedule { DId = did };
            return ShowSchedule(model, date ?? DateTime.Today.AddDays(1));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Schedule(DoctorSchedule model)
        {
            string? error = Check(model);
            if (error == null)
            {
                string result = dob.SaveSchedule(model);
                if (result == "Schedule saved")
                {
                    TempData["Success"] = result;
                    return RedirectToAction("Schedule", new { did = model.DId });
                }
                error = result;
            }
            ViewBag.Error = error;
            return ShowSchedule(model, DateTime.Today.AddDays(1));
        }


        private IActionResult ShowSchedule(DoctorSchedule model, DateTime previewDate)
        {
            var schedules = dob.GetSchedules();

            var doctor = dob.GetAllDoctors()
                            .FirstOrDefault(d => d.DoctorId == model.DId);

            if (model.DId > 0 && doctor == null)
                return RedirectToAction("AllDoctors");

            bool editing = model.DId > 0 &&
                           schedules.Any(s => s.DId == model.DId);

            // Doctor dropdown (exclude doctors who already have schedules)
            var doneIds = schedules.Select(s => s.DId).ToList();

            var groups = new Dictionary<string, SelectListGroup>();
            var items = new List<SelectListItem>();

            foreach (var d in dob.GetAllDoctors()
                                 .Where(d => !doneIds.Contains(d.DoctorId))
                                 .OrderBy(d => d.DepartmentName)
                                 .ThenBy(d => d.DoctorName))
            {
                string dept = d.DepartmentName ?? "Unassigned";

                if (!groups.ContainsKey(dept))
                    groups[dept] = new SelectListGroup { Name = dept };

                items.Add(new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = $"Dr. {d.DoctorName} ({d.Qualification}, ID {d.DoctorId})",
                    Group = groups[dept]
                });
            }

            ViewBag.Doctors = items;
            ViewBag.Schedules = schedules;
            ViewBag.Editing = editing;
            ViewBag.PreviewDate = previewDate;

            if (editing)
            {
                model.DoctorName = doctor!.DoctorName;

                ViewBag.Doctor = doctor;
                ViewBag.HasSchedule = true;

                ViewBag.OnLeave = dob.GetLeaves(model.DId)
                                    .Any(l => l.Date == previewDate.Date);

                model.Slots = dob.GetSlots(model.DId, previewDate);
            }
            else
            {
                ViewBag.HasSchedule = false;
                ViewBag.OnLeave = false;
            }

            return View("Schedule", model);
        }


        private string? Check(DoctorSchedule m)
        {
            bool Fits(TimeSpan t) => (t - m.StartTime).TotalMinutes % m.SlotMinutes == 0;

            if (m.DId <= 0) return "Select a doctor.";
            if (m.SlotMinutes <= 0) return "Select a slot length.";
            if (m.EndTime <= m.StartTime) return "End time must be after start time.";
            if (!Fits(m.EndTime)) return "Working hours must divide evenly into slots.";
            if (m.BreakStart == null && m.BreakEnd == null) return null;
            if (m.BreakStart == null || m.BreakEnd == null) return "Enter both break times.";
            if (m.BreakStart < m.StartTime || m.BreakEnd > m.EndTime || m.BreakEnd <= m.BreakStart)
                return "Break must be inside working hours.";
            if (!Fits(m.BreakStart.Value) || !Fits(m.BreakEnd.Value))
                return "Break times must line up with the slots.";
            return null;
        }

        // ---------- Leaves (holidays) ----------
        [HttpGet]
        public IActionResult Leaves(int did)
        {
            var schedules = dob.GetSchedules();
            ViewBag.Doctors = new SelectList(
                schedules.Select(s => new { s.DId, Label = $"Dr. {s.DoctorName} (ID {s.DId})" }),
                "DId", "Label", did);
            ViewBag.DId = did;
            ViewBag.Leaves = did > 0 ? dob.GetLeaves(did) : new List<DateTime>();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddLeave(int did, DateTime date)
        {
            if (did <= 0 || date.Date < DateTime.Today)
                TempData["Error"] = "Pick a doctor and a date that is today or later.";
            else
            {
                string result = dob.AddLeave(did, date);
                TempData[result == "Leave marked" ? "Success" : "Error"] = result;
            }
            return RedirectToAction("Leaves", new { did });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveLeave(int did, DateTime date)
        {
            dob.RemoveLeave(did, date);
            return RedirectToAction("Leaves", new { did });
        }

    }
}