using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
namespace ASPCoreProjectHospital.Models
{
    public class HospitalDB
    {
        SqlConnection con = new SqlConnection(@"Data Source=DRAGON\SQLEXPRESS;Initial Catalog=ASPCoreProjectHospital;Integrated Security=True");
        public string Patient_Registration(PatientRegistration ob)
        {
            try
            {
                SqlCommand cmd1 = new SqlCommand("sp_LoginGetMaxId", con);
                cmd1.CommandType = CommandType.StoredProcedure;

                con.Open();
                var getmaxid = cmd1.ExecuteScalar();
                con.Close();

                int mid = 0;

                if (getmaxid != null && getmaxid != DBNull.Value)
                {
                    mid = Convert.ToInt32(getmaxid);
                }

                int regid = 0;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                // Insert Patient Details
                SqlCommand cmd2 = new SqlCommand("sp_RegistrationPatients", con);
                cmd2.CommandType = CommandType.StoredProcedure;

                cmd2.Parameters.AddWithValue("@pid", regid);
                cmd2.Parameters.AddWithValue("@pname", ob.PatientName);
                cmd2.Parameters.AddWithValue("@dob", ob.PDOB);
                cmd2.Parameters.AddWithValue("@gender", ob.PGender);
                cmd2.Parameters.AddWithValue("@bloodgroup", ob.PBloodGroup);
                cmd2.Parameters.AddWithValue("@addr", ob.PAddress);
                cmd2.Parameters.AddWithValue("@age", ob.PAge);

                con.Open();
                cmd2.ExecuteNonQuery();
                con.Close();

                // Insert Login Details
                SqlCommand cmd3 = new SqlCommand("sp_Logins", con);
                cmd3.CommandType = CommandType.StoredProcedure;

                cmd3.Parameters.AddWithValue("@regid", regid);
                cmd3.Parameters.AddWithValue("@uname", ob.PUsername);
                cmd3.Parameters.AddWithValue("@pass", ob.PPassword);
                cmd3.Parameters.AddWithValue("@roles", "Patient");
                cmd3.Parameters.AddWithValue("@statuss", 1);

                con.Open();
                cmd3.ExecuteNonQuery();
                con.Close();

                return "Successfully Registered";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                return ex.Message;
            }
        }
        public string Doctor_Registration(DoctorRegistration ob)
        {
            try
            {
                SqlCommand cmd1 = new SqlCommand("sp_LoginGetMaxId", con);
                cmd1.CommandType = CommandType.StoredProcedure;

                con.Open();
                var getmaxid = cmd1.ExecuteScalar();
                con.Close();

                int mid = 0;

                if (getmaxid != null && getmaxid != DBNull.Value)
                {
                    mid = Convert.ToInt32(getmaxid);
                }

                int regid = 0;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                // Insert Doctor Details
                SqlCommand cmd2 = new SqlCommand("sp_RegistrationDoctors", con);
                cmd2.CommandType = CommandType.StoredProcedure;

                cmd2.Parameters.AddWithValue("@did", regid);
                cmd2.Parameters.AddWithValue("@dname", ob.DoctorName);
                cmd2.Parameters.AddWithValue("@depid", ob.DepId);
                cmd2.Parameters.AddWithValue("@qual", ob.DQualification);
                cmd2.Parameters.AddWithValue("@exp", ob.DExperiance);
                cmd2.Parameters.AddWithValue("@con", ob.Fee);
                cmd2.Parameters.AddWithValue("@pho", ob.DPhoto);
                cmd2.Parameters.AddWithValue("@age", ob.DAge);

                con.Open();
                cmd2.ExecuteNonQuery();
                con.Close();

                // Insert Login Details
                SqlCommand cmd3 = new SqlCommand("sp_Logins", con);
                cmd3.CommandType = CommandType.StoredProcedure;

                cmd3.Parameters.AddWithValue("@regid", regid);
                cmd3.Parameters.AddWithValue("@uname", "DrGreen");
                cmd3.Parameters.AddWithValue("@pass", "Drgreen@321");
                cmd3.Parameters.AddWithValue("@roles", "Doctor");
                cmd3.Parameters.AddWithValue("@statuss", 1);

                con.Open();
                cmd3.ExecuteNonQuery();
                con.Close();

                return "Successfully Registered";
            }
            catch (Exception ex) 
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message;
            }
        }
        public string Admin_Registration(AdminRegistration ob)
        {
            try
            {
                SqlCommand cmd1 = new SqlCommand("sp_LoginGetMaxId", con);
                cmd1.CommandType = CommandType.StoredProcedure;

                con.Open();
                var getmaxid = cmd1.ExecuteScalar();
                con.Close();

                int mid = 0;

                if (getmaxid != null && getmaxid != DBNull.Value)
                {
                    mid = Convert.ToInt32(getmaxid);
                }

                int regid = 0;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                // Insert Admin Details
                SqlCommand cmd2 = new SqlCommand("sp_RegistrationAdmin", con);
                cmd2.CommandType = CommandType.StoredProcedure;

                cmd2.Parameters.AddWithValue("@aid", regid);
                cmd2.Parameters.AddWithValue("@emp", ob.EmployeeName);
                cmd2.Parameters.AddWithValue("@des", ob.Designation);

                con.Open();
                cmd2.ExecuteNonQuery();
                con.Close();

                // Insert Login Details
                SqlCommand cmd3 = new SqlCommand("sp_Logins", con);
                cmd3.CommandType = CommandType.StoredProcedure;

                cmd3.Parameters.AddWithValue("@regid", regid);
                cmd3.Parameters.AddWithValue("@uname", ob.AUsername);
                cmd3.Parameters.AddWithValue("@pass","pass");
                cmd3.Parameters.AddWithValue("@roles", "Admin");
                cmd3.Parameters.AddWithValue("@statuss", 1);

                con.Open();
                cmd3.ExecuteNonQuery();
                con.Close();

                return "Successfully Registered";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message;
            }
        }
        public string GetLoginRole(Login ob)
        {
            try
            {
                SqlCommand cmds = new SqlCommand("Login_GetId", con);
                cmds.CommandType = CommandType.StoredProcedure;
                cmds.Parameters.AddWithValue("@uname", ob.LUsername);
                cmds.Parameters.AddWithValue("@pass", ob.LPassword);
                con.Open();

                var result1 = cmds.ExecuteScalar();

                con.Close();

                if (result1 != null && Convert.ToInt32(result1) == 1)
                {
                    SqlCommand cmd = new SqlCommand("sp_GetRoleFromLogin", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@uname", ob.LUsername);
                    cmd.Parameters.AddWithValue("@pass", ob.LPassword);
                    con.Open();

                    var result = cmd.ExecuteScalar();

                    con.Close();
                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return "Invalid Username or Password or could not find Role!";
                    }
                }
                else
                {
                    return ("Invalid Username or Password!");
                }
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message;
            }
        }
        public List<SelectListItem> GetDepartments()
        {
            var list = new List<SelectListItem>();
            using (SqlCommand cmd = new SqlCommand("sp_Department_GetAll", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = dr["DepId"].ToString(),
                            Text = dr["DepartmentName"].ToString()
                        });
                    }
                }
                con.Close();
            }
            return list;
        }
        private int GetCount(string procName)
        {
            using (SqlCommand cmd = new SqlCommand(procName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                var result = cmd.ExecuteScalar();
                con.Close();

                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        public AdminDashBoard GetDashboardCounts()
        {
            var obj = new AdminDashBoard();
            try
            {
                obj.TotalPatients = GetCount("sp_GetCountAllPatients");
                obj.TotalDoctors = GetCount("sp_GetCountAllDoctors");
                obj.TotalAppointments = GetCount("sp_GetCountAllAppointments");
                obj.TotalDepartments = GetCount("sp_GetCountAllDepartments");
                obj.Departments = GetDepartmentCards();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                // counts stay 0 if something fails
            }
            return obj;
        }
        public List<DepartmentCard> GetDepartmentCards()
        {
            var list = new List<DepartmentCard>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAllDepartments", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new DepartmentCard
                            {
                                DepId = Convert.ToInt32(dr["DepId"]),
                                DepartmentName = dr["DepartmentName"].ToString(),
                                DoctorCount = Convert.ToInt32(dr["DoctorCount"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetDepartmentCards: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
            return list;
        }

        public DepartmentDoctors GetDoctorsByDepartment(int depId)
        {
            var obj = new DepartmentDoctors { DepId = depId };
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetDoctorsByDepartment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@depid", depId);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            obj.Doctors.Add(new DoctorDetails
                            {
                                DoctorId = Convert.ToInt32(dr["DoctorId"]),
                                DoctorName = dr["DoctorName"].ToString(),
                                Qualification = dr["Qualification"].ToString(),
                                Experience = dr["Experience"].ToString(),
                                Fee = dr["Fee"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Fee"]),
                                Photo = dr["Photo"] == DBNull.Value ? "" : dr["Photo"].ToString(),
                                Age = dr["Age"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Age"])
                            });
                        }
                    }
                    con.Close();
                }

                // department name, using your existing dropdown method
                obj.DepartmentName = GetDepartments()
                    .FirstOrDefault(x => x.Value == depId.ToString())?.Text ?? "Department";
            }
            catch
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
            return obj;
        }



        public DepartmentDoctors GetDoctorsByDepartmentAdmin(int depId)
        {
            var obj = new DepartmentDoctors { DepId = depId };
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetDoctorsByDepartmentAdmin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@depid", depId);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            obj.Doctors.Add(new DoctorDetails
                            {
                                DoctorId = Convert.ToInt32(dr["DoctorId"]),
                                DoctorName = dr["DoctorName"].ToString(),
                                Qualification = dr["Qualification"].ToString(),
                                Experience = dr["Experience"].ToString(),
                                Fee = dr["Fee"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Fee"]),
                                Photo = dr["Photo"] == DBNull.Value ? "" : dr["Photo"].ToString(),
                                Age = dr["Age"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Age"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetDoctorsByDepartment: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }

            // Runs after the connection is closed, so it can safely reuse con
            obj.DepartmentName = GetDepartments()
                .FirstOrDefault(x => x.Value == depId.ToString())?.Text ?? "Department";

            return obj;
        }
        public List<DoctorDetails> GetAllDoctors()
        {
            var list = new List<DoctorDetails>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAlltheDoctorsInfo", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new DoctorDetails
                            {
                                DoctorId = Convert.ToInt32(dr["DoctorId"]),
                                DoctorName = dr["DoctorName"].ToString(),
                                Qualification = dr["Qualification"].ToString(),
                                Experience = dr["Experience"].ToString(),
                                Fee = dr["Fee"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Fee"]),
                                Photo = dr["Photo"] == DBNull.Value ? "" : dr["Photo"].ToString(),
                                Age = dr["Age"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Age"]),
                                DepartmentName = dr["DepartmentName"] == DBNull.Value
                                                    ? "Unassigned"
                                                    : dr["DepartmentName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetAllDoctors: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
            return list;
        }
        public List<PatientDetails> GetAllPatients()
        {
            var list = new List<PatientDetails>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAllPatientsInfo", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new PatientDetails
                            {
                                PatientId = Convert.ToInt32(dr["PatientId"]),
                                PatientName = dr["PatientName"].ToString(),
                                DOB = dr["DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DOB"]),
                                Gender = dr["Gender"].ToString(),
                                BloodGroup = dr["BloodGroup"].ToString(),
                                Address = dr["Address"].ToString(),
                                Age = dr["Age"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Age"]),
                                TotalAppointments = Convert.ToInt32(dr["TotalAppointments"]),
                                Doctors = dr["Doctors"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetAllPatients: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
            return list;
        }
        // Paste ALL of these inside the HospitalDB class (delete the old schedule methods first)

        public string SaveSchedule(DoctorSchedule ob)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_SaveSchedule", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@did", ob.DId);
                cmd.Parameters.AddWithValue("@start", ob.StartTime);
                cmd.Parameters.AddWithValue("@end", ob.EndTime);
                cmd.Parameters.AddWithValue("@bstart", (object?)ob.BreakStart ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bend", (object?)ob.BreakEnd ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@mins", ob.SlotMinutes);
                con.Open();
                cmd.ExecuteNonQuery();
                return "Schedule saved";
            }
            catch (Exception ex) { return ex.Message; }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public List<DoctorSchedule> GetSchedules()
        {
            var list = new List<DoctorSchedule>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GetSchedules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new DoctorSchedule
                        {
                            DId = Convert.ToInt32(dr["DId"]),
                            DoctorName = dr["DoctorName"].ToString(),
                            StartTime = (TimeSpan)dr["StartTime"],
                            EndTime = (TimeSpan)dr["EndTime"],
                            BreakStart = dr["BreakStart"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["BreakStart"],
                            BreakEnd = dr["BreakEnd"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["BreakEnd"],
                            SlotMinutes = Convert.ToInt32(dr["SlotMinutes"])
                        });
                    }
                }
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return list;
        }

        public List<TimeSlot> GetSlots(int did, DateTime date)
        {
            var list = new List<TimeSlot>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GetSlots", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@date", date);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new TimeSlot
                        {
                            SlotStart = (TimeSpan)dr["SlotStart"],
                            SlotEnd = (TimeSpan)dr["SlotEnd"],
                            IsBooked = (bool)dr["IsBooked"],
                            TId = Convert.ToInt32(dr["TId"])
                        });
                    }
                }
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return list;
        }

        public List<DateTime> GetLeaves(int did)
        {
            var list = new List<DateTime>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GetLeaves", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@did", did);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) list.Add(Convert.ToDateTime(dr["LeaveDate"]));
                }
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return list;
        }

        public string AddLeave(int did, DateTime date)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddLeave", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@date", date);
                con.Open();
                cmd.ExecuteNonQuery();
                return "Leave marked";
            }
            catch (Exception ex) { return ex.Message; }   // shows the friendly message from the procedure
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public void RemoveLeave(int did, DateTime date)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_RemoveLeave", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@date", date);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }
        private void Exec(string proc, Action<SqlCommand> setup, Action<SqlDataReader>? read = null)
        {
            try
            {
                using var cmd = new SqlCommand(proc, con) { CommandType = CommandType.StoredProcedure };
                setup(cmd);
                con.Open();
                if (read == null) cmd.ExecuteNonQuery();
                else
                {
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read()) read(dr);
                }
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        public int GetRegId(string user, string pass)
        {
            int id = 0;
            Exec("sp_GetRegIdFromLogin",
                 c => { c.Parameters.AddWithValue("@uname", user); c.Parameters.AddWithValue("@pass", pass); },
                 r => id = Convert.ToInt32(r["RegId"]));
            return id;
        }

        public (string Name, string Username) GetDoctorHeader(int did)
        {
            string name = "", user = "";
            Exec("sp_GetDoctorHeader", c => c.Parameters.AddWithValue("@did", did),
                 r => { name = r["DoctorName"].ToString() ?? ""; user = r["Usernames"].ToString() ?? ""; });
            return (name, user);
        }

        public string ChangeDoctorLogin(int did, ChangeLogin m)
        {
            try
            {
                Exec("sp_ChangeDoctorLogin", c =>
                {
                    c.Parameters.AddWithValue("@did", did);
                    c.Parameters.AddWithValue("@current", m.CurrentPassword ?? "");
                    c.Parameters.AddWithValue("@newuser", m.NewUsername ?? "");
                    c.Parameters.AddWithValue("@newpass", m.NewPassword ?? "");
                });
                return "Saved";
            }
            catch (Exception ex) { return ex.Message; }
        }

        public List<AppointmentRow> GetAppointments(int did, DateTime date)
        {
            var list = new List<AppointmentRow>();
            Exec("sp_GetDoctorAppointments",
                 c => { c.Parameters.AddWithValue("@did", did); c.Parameters.AddWithValue("@date", date); },
                 r => list.Add(new AppointmentRow
                 {
                     AppointmentId = Convert.ToInt32(r["AppointmentId"]),
                     PatientName = r["PName"].ToString(),
                     Age = Convert.ToInt32(r["Age"]),
                     Gender = r["Gender"].ToString(),
                     Reason = r["Reason"].ToString(),
                     Status = Convert.ToInt32(r["Status"]),
                     SlotStart = (TimeSpan)r["SlotStart"],
                     SlotEnd = (TimeSpan)r["SlotEnd"]
                 }));
            return list;
        }

        public ConsultPage? GetConsultPage(int id, int did)
        {
            ConsultPage? m = null;
            Exec("sp_GetAppointmentDetail",
                 c => { c.Parameters.AddWithValue("@id", id); c.Parameters.AddWithValue("@did", did); },
                 r => m = new ConsultPage
                 {
                     AppointmentId = Convert.ToInt32(r["AppointmentId"]),
                     PId = Convert.ToInt32(r["PId"]),
                     PatientName = r["PName"].ToString(),
                     DOB = r["DOB"] == DBNull.Value ? null : Convert.ToDateTime(r["DOB"]),
                     Age = Convert.ToInt32(r["Age"]),
                     Gender = r["Gender"].ToString(),
                     BloodGroup = r["Blood_Group"].ToString(),
                     Address = r["Address"].ToString(),
                     Reason = r["Reason"].ToString(),
                     Status = Convert.ToInt32(r["Status"]),
                     SlotDate = Convert.ToDateTime(r["SlotDate"]),
                     SlotStart = (TimeSpan)r["SlotStart"],
                     SlotEnd = (TimeSpan)r["SlotEnd"],
                     Diagnosis = r["Diagnosis"] == DBNull.Value ? null : r["Diagnosis"].ToString(),
                     Notes = r["Notes"] == DBNull.Value ? null : r["Notes"].ToString(),
                     Prescription = r["Prescription"] == DBNull.Value ? null : r["Prescription"].ToString(),
                     FollowUpDate = r["FollowUpdateDate"] == DBNull.Value ? null : Convert.ToDateTime(r["FollowUpdateDate"])
                 });

            if (m != null)
            {
                var page = m;
                Exec("sp_GetPatientHistory",
                     c => { c.Parameters.AddWithValue("@pid", page.PId); c.Parameters.AddWithValue("@exclude", id); },
                     r => page.History.Add(new VisitHistory
                     {
                         SlotDate = Convert.ToDateTime(r["SlotDate"]),
                         DoctorName = r["DoctorName"].ToString(),
                         DepartmentName = r["DepartmentName"].ToString(),
                         Reason = r["Reason"].ToString(),
                         Diagnosis = r["Diagnosis"].ToString(),
                         Notes = r["Notes"].ToString(),
                         Prescription = r["Prescription"].ToString(),
                         FollowUpDate = r["FollowUpdateDate"] == DBNull.Value ? null : Convert.ToDateTime(r["FollowUpdateDate"])
                     }));
            }
            return m;
        }

        public string SaveConsultation(ConsultPage m, int did)
        {
            try
            {
                Exec("sp_SaveConsultation", c =>
                {
                    c.Parameters.AddWithValue("@id", m.AppointmentId);
                    c.Parameters.AddWithValue("@did", did);
                    c.Parameters.AddWithValue("@diag", m.Diagnosis ?? "");
                    c.Parameters.AddWithValue("@notes", m.Notes ?? "");
                    c.Parameters.AddWithValue("@presc", m.Prescription ?? "");
                    c.Parameters.AddWithValue("@follow", (object?)m.FollowUpDate ?? DBNull.Value);
                });
                return "Saved";
            }
            catch (Exception ex) { return ex.Message; }
        }

        public string BookAppointment(int pid, int did, int tid, string reason)
        {
            try
            {
                Exec("sp_BookAppointment", c =>
                {
                    c.Parameters.AddWithValue("@pid", pid);
                    c.Parameters.AddWithValue("@did", did);
                    c.Parameters.AddWithValue("@tid", tid);
                    c.Parameters.AddWithValue("@reason", reason);
                });
                return "Booked";
            }
            catch (Exception ex) { return ex.Message; }
        }
        // 1) Paste these inside the HospitalDB class (they use the Exec helper from the doctor page step)

        public string GetPatientName(int pid)
        {
            string name = "";
            Exec("sp_GetPatientName", c => c.Parameters.AddWithValue("@pid", pid),
                 r => name = r["PName"].ToString() ?? "");
            return name;
        }

        public List<PatientAppointment> GetPatientAppointments(int pid)
        {
            var list = new List<PatientAppointment>();
            Exec("sp_GetPatientAppointments", c => c.Parameters.AddWithValue("@pid", pid),
                 r => list.Add(new PatientAppointment
                 {
                     AppointmentId = Convert.ToInt32(r["AppointmentId"]),
                     DoctorName = r["DoctorName"].ToString(),
                     DepartmentName = r["DepartmentName"].ToString(),
                     Reason = r["Reason"].ToString(),
                     Status = Convert.ToInt32(r["Status"]),
                     SlotDate = Convert.ToDateTime(r["SlotDate"]),
                     SlotStart = (TimeSpan)r["SlotStart"],
                     SlotEnd = (TimeSpan)r["SlotEnd"]
                 }));
            return list;
        }

        public MyConsultation? GetMyConsultation(int id, int pid)
        {
            MyConsultation? m = null;
            Exec("sp_GetMyConsultation",
                 c => { c.Parameters.AddWithValue("@id", id); c.Parameters.AddWithValue("@pid", pid); },
                 r => m = new MyConsultation
                 {
                     DoctorName = r["DoctorName"].ToString(),
                     Diagnosis = r["Diagnosis"].ToString(),
                     Notes = r["Notes"].ToString(),
                     Prescription = r["Prescription"].ToString(),
                     FollowUpDate = r["FollowUpDate"] == DBNull.Value ? null : Convert.ToDateTime(r["FollowUpDate"])
                 });
            return m;
        }


        public (string Result, int DId) CancelAppointment(int id, int pid)
        {
            int did = 0;
            try
            {
                Exec("sp_CancelAppointment",
                     c => { c.Parameters.AddWithValue("@id", id); c.Parameters.AddWithValue("@pid", pid); },
                     r => did = Convert.ToInt32(r["DId"]));
                return ("Cancelled", did);
            }
            catch (Exception ex) { return (ex.Message, 0); }
        }

    }
}
