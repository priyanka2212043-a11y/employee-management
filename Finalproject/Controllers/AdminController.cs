using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Finalproject.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=finalproject;Integrated Security=True;");
        // GET: Admin
        public ActionResult dashboard()
        {
            return View();
        }

        public ActionResult addopening()
        {
            return View();
        }
        [HttpPost]
        public ActionResult addopening(string title, string detail, string type, string city, int? minsalary, int? maxsalary, string gender, string shift, string exp, string education, string vacany, DateTime lastdate)
        {


            string command = $"insert into tbl_opening values('{title}','{detail}','{type}','{city}',{minsalary},{maxsalary},'{gender}','{shift}','{exp}','{education}','{vacany}','{lastdate.ToString("yyyy-MM-dd")}','{DateTime.Now.ToString("yyyy-MM-dd")}',1)";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return Content("<script>alert('Opening added.');location.href='/Admin/addopening'</script>");
        }
        public ActionResult applicationdetails()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from tbl_application order by id asc", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.application = data;
            return View();
        }
        public ActionResult leaveapplication()
        {
            string command = $"select * from tbl_leave order by id desc";
            SqlDataAdapter adapter = new SqlDataAdapter(command, con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.leave = data;
            return View();
        }
        public ActionResult emplist()
        {

            SqlDataAdapter adapter = new SqlDataAdapter("select * from tbl_application where ishired = 1", con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.employee = data;
            return View();
        }
        public ActionResult salaryslip()
        {
            return View();
        }

        public ActionResult openingList()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("select * from tbl_opening", con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.opening = data;
            return View();

        }

        public ActionResult enquiries()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from tbl_enquiry", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.enquiry = data;
            return View();
        }
  
        public ActionResult hired(int appid,string email)
        {
            if (email == null)
            {
                return Content("<script>alert('Please select a profile.');location.href='/admin/applicationdetails'</script>");
            }
            else
            {
                string command = $"update tbl_application set ishired =1 where id='{appid}'";
                SqlCommand cmd = new SqlCommand(command, con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                //send mail to the user to congratualate that you are hired
                MailMessage mail = new MailMessage("priyanka72586@gmail.com", email);
                mail.Subject = "Congratulations from Techpile-Hiring";
                mail.Body = "Congratulation!! You are hired in our company. Here is your Login id and Password to access employee fracility.<br/><br/>Your Login Id is : {email<br></br> Your Password is : techpile <br></br/>feel free to contact us on : 6307923115 any time if you have any query.";
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("priyanka72586@gmail.com", "yccj bsns pjvq fgah");
                smtp.EnableSsl = true;
                smtp.Send(mail);
                //Save the login id and password od employee into btl_login
                string sqlcmd = $"insert into tbl_emplogin values('{email}','techpile',{appid})";
                SqlCommand cmd1 = new SqlCommand(sqlcmd,con);
                con.Open();
                cmd1.ExecuteNonQuery();
                con.Close();
                return RedirectToAction("applicationdetails");
            }
        }

    
        public ActionResult rejected(int? appid)
        {
            string command = $"update tbl_application set isrejected =1 where id='{appid}'";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("applicationdetails");
        }
        public ActionResult acceptleave(int? id)
        {
            string command = $"update tbl_leave set isaccepted=1 where id={id}";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("leaveapplication");
        }
        public ActionResult rejectleave(int? id)
        {
            string command = $"update tbl_leave set isrejected=0 where id={id}";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("leaveapplication");
        }
    }

}

