using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u23564556_Practical_09.Models;

namespace Tutorial14.Controllers
{
    
    public class HomeController : Controller
    {
        SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Insert()
        {
            var clubs = Repository.GetClub();

            var vm = new insertViewModel
            {
                Clubs = clubs.Select(c => new SelectListItem
                {
                    Value = c.ClubID.ToString(),
                    Text = c.ClubName
                }).ToList()
            };
            return View(vm);
        }



        [HttpPost]
        public ActionResult DoInsert(insertViewModel model)
        {
            try
            {
                // Build the command with parameters to prevent SQL injection
                string sql = "INSERT INTO Members (Member_Name, Club_Name, Member_Age, Membership_Fee) " +
                             "VALUES (@name, @club, @age, @fee)";

                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.AddWithValue("@name", model.Name);
                    // For club name, get the selected club text from your repo or just pass it from the form:
                    var club = Repository.GetClub().FirstOrDefault(c => c.ClubID == model.SelectedClubID)?.ClubName ?? "";
                    cmd.Parameters.AddWithValue("@club", club);

                    cmd.Parameters.AddWithValue("@age", model.Age);
                    cmd.Parameters.AddWithValue("@fee", model.MFees);

                    myConnection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    ViewBag.Message = "Success: " + rowsAffected + " rows added.";
                }
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }

            // After insertion, reload dropdown list for the view again
            var clubs = Repository.GetClub();
            model.Clubs = clubs.Select(c => new SelectListItem
            {
                Value = c.ClubID.ToString(),
                Text = c.ClubName
            }).ToList();

            return View("Insert", model);
        }





        public Member GetMemberById(int memberId)
        {
            Member member = null;
            string sql = "SELECT Member_ID, Member_Name, Club_Name, Member_Age, Membership_Fee FROM Members WHERE Member_ID = @id";

            using (SqlConnection conn = new SqlConnection(Globals.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", memberId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        member = new Member
                        {
                            Member_ID = (int)reader["Member_ID"],
                            Member_Name = reader["Member_Name"].ToString(),
                            Club_Name = reader["Club_Name"].ToString(),
                            Member_Age = (int)reader["Member_Age"],
                            Membership_Fee = (decimal)reader["Membership_Fee"]
                        };
                    }
                }
            }

            return member;
        }





        public ActionResult Update(int? id)
        {
            var clubs = Repository.GetClub();
            var vm = new UpdateViewModel
            {
                Clubs = clubs.Select(c => new SelectListItem
                {
                    Value = c.ClubID.ToString(),
                    Text = c.ClubName
                }).ToList()
            };

            if (id.HasValue)
            {
                var member = GetMemberById(id.Value); // You need to write this method to get member from DB

                if (member != null)
                {
                    vm.MemberID = member.Member_ID;
                    vm.Name = member.Member_Name;
                    vm.SelectedClubID = clubs.FirstOrDefault(c => c.ClubName == member.Club_Name)?.ClubID ?? 0;
                    vm.Age = member.Member_Age;
                    vm.MFees = member.Membership_Fee;
                }
                else
                {
                    ViewBag.Message = "Member not found";
                }
            }

            return View(vm);
        }

        [HttpPost]
        public ActionResult DoUpdate(UpdateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string sql = @"UPDATE Members
                               SET Member_Name = @name,
                                   Club_Name = @club,
                                   Member_Age = @age,
                                   Membership_Fee = @fee
                               WHERE Member_ID = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                    {
                        cmd.Parameters.AddWithValue("@name", model.Name);

                        var club = Repository.GetClub().FirstOrDefault(c => c.ClubID == model.SelectedClubID)?.ClubName ?? "";
                        cmd.Parameters.AddWithValue("@club", club);

                        cmd.Parameters.AddWithValue("@age", model.Age);
                        cmd.Parameters.AddWithValue("@fee", model.MFees);
                        cmd.Parameters.AddWithValue("@id", model.MemberID);

                        myConnection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        ViewBag.Message = "Success: " + rowsAffected + " rows updated.";
                    }
                }
                catch (Exception err)
                {
                    ViewBag.Message = "Error: " + err.Message;
                }
                finally
                {
                    myConnection.Close();
                }
            }
            else
            {
                ViewBag.Message = "Model is invalid!";
            }

            // Reload dropdown clubs for the view
            var clubs = Repository.GetClub();
            model.Clubs = clubs.Select(c => new SelectListItem
            {
                Value = c.ClubID.ToString(),
                Text = c.ClubName
            }).ToList();

            return View("Update", model);
        }


        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult DoDelete(int id)
        {
            try
            {
                SqlCommand myDeleteCommand = new SqlCommand("Delete from Members where Member_ID=" + id, myConnection);

                myConnection.Open();
                int rowsAffected = myDeleteCommand.ExecuteNonQuery();
                ViewBag.Message = "Success: " + rowsAffected + " rows deleted.";
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}