using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace Finalproject.Controllers
{
    public class empController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=finalproject;Integrated Security=True;");
        // GET: emp
        public ActionResult dashboard()
        {
            return View();
        }
        public ActionResult myprofile()
        {
            string email = "";
            if (Session["emp"] != null)
            {
                email = Session["emp"].ToString();
            }
            else
            {
                return Content("<script>alert('Login First');location.href='/home/emplogin'</script>");
            }
            string command = $"select * from tbl_application where emailid ='{email}' and ishired=1";
            SqlDataAdapter adapter = new SqlDataAdapter(command,con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            ViewBag.user = dt;
            return View();
        }
        public ActionResult changepassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult changepassword(string opass, string npass, string cpass)
        {
            if (npass.Equals(cpass))
            {
                if (npass.Equals(opass))
                {
                    return Content("<script>alert(' New Password and old password should be differnt.');location.href='/emp/changepassword'</script>");
                }

                else
                {
                    //change the password
                    string email = Session["emp"].ToString();
                    string command = $"update tbl_emplogin set password='{npass}' where email='{email}' and password= '{opass}'";
                    SqlCommand cmd = new SqlCommand(command, con);
                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    con.Close();
                    if (result>0)
                    {
                        Session.RemoveAll();
                        return Content("<script>alert(' Password updated.');location.href='/home/emplogin'</script>");
                    }
                    else
                    {
                        return Content("<script>alert('Password could not changed. old password is incorrect .');location.href='/emp/changepassword'</script>");
                    }
                }

            }
            else
            {
                return Content("<script>alert('  Password and confrim password should match.');location.href='/emp/changepassword'</script>");
            }
            return View();
        }

                public ActionResult leaveapplication()
                {
                    return View();
                }
        [HttpPost]
        public ActionResult Leaveapplication(string subject, string detail, DateTime fromdate, DateTime todate, HttpPostedFileBase file)
        {
            string filename = "";
            if (file != null)
            {
                filename = file.FileName;
                file.SaveAs(Server.MapPath("/Content/leavefile/" + file.FileName));
            }
            int totaldays = 0;
            TimeSpan time = todate - fromdate;
            totaldays = time.Days;

            string userid = Session["emp"].ToString();
            string command = $"insert into tbl_leave values('{userid}','{subject}','{fromdate}','{todate}','{DateTime.Now.ToString("yyyy-MM-dd")}',{totaldays},0,'{filename}','{detail}')";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return Content("<script>alert('Application sent successfully please wait for admin.');location.href='/emp/leaveapplicationstatus'</script>");

        }
        public ActionResult attendance()
        {
            string email = "";
            if (Session["emp"] != null)
            {
                email = Session["emp"].ToString();
            }
            else
            {
                return Content("<script>alert('Login First');location.href='/home/emplogin'</script>");
            }
            string command = $"select * from tbl_attendance where empid='{email}'  and adate ='{DateTime.Now.ToString("yyyy-MM-dd")}'";
            SqlDataAdapter adapter = new SqlDataAdapter(command, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
        [HttpPost]
        public ActionResult attendance( int? id)
        {
            string command = $"insert into tbl_attendance values('{Session["emp"]}' ,  '{DateTime.Now.ToShortTimeString()}', '{DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}') ";
            SqlCommand cmd = new SqlCommand(command,con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return Content("<script>alert(' your attendace is marked for today.');location.href='/emp/attendance'</script>");

         
        }
        public ActionResult leaveapplicationstatus()
        {
            string email = "";
            if (Session["emp"] !=null)
            {
                email = Session["emp"].ToString();
            }
            else
            {
                return Content("<script>alert('Login First');location.href='/home/emplogin'</script>");
            }
                
            string command = $"select * from tbl_leave where empid='{email}' order by id desc";
            SqlDataAdapter adapter = new SqlDataAdapter(command, con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.leave = data;
            return View();
        }
        public ActionResult logout ()
        {
            Session.RemoveAll();
            return RedirectToAction("emplogin", "home");
        }
    }
}