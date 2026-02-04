using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;

namespace Finalproject.Controllers
{
    public class HomeController : Controller
    {

        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=finalproject;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult about()
        {
            return View();
        }
        
        public ActionResult contact()
        {

            return View();
        }
        [HttpPost]
        public ActionResult contact( string name, string email, int? mobile, string message)
        {
            string command = $"insert into tbl_enquiry values(' {name}' , '{email}' , '{mobile}' , '{message}', '{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return Content("<script>alert('Thank for your qnquiry');location.href='/home/contact'</script>");
            
        }
        public ActionResult team()
        {
            return View();
        }
        public ActionResult Opening()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from tbl_opening order by id desc", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.opening = data;
            return View();
        }
        public ActionResult apply(int? jobid)
        {

            if (jobid.HasValue)
            {
                return View();
            }
            else
            {
                return Content("<script>alert('please select a job to apply');location.href='/home/Opening'</script>", "text/html");

            }


        }
        [HttpPost]
        public ActionResult apply(int? jobid, string name, string email, long? mobile, string address, string quali, string exp, int? salary, string gender, HttpPostedFileBase profile ,HttpPostedFileBase resume)
        {
            string command = $"insert into tbl_application values( {jobid},'{name}','{mobile}','{email}', '{address}' , '{quali}' ,'{exp}', '{salary}', '{gender}' , '{resume.FileName}' , '{profile.FileName}' , '{DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}', 1, 0 , 0)";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            //move to upload file in the server folder
            resume.SaveAs(Server.MapPath("/Content/resume/") + resume.FileName);
            resume.SaveAs(Server.MapPath("/Content/resume/") + profile.FileName);
            return Content("<script>alert('Successfully applied Please Wait For Admin Response');location.href ='/home/opening'</Script>");
        }
        public ActionResult login()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult login(string userid, string password)
        {
            //return RedirectToAction("Dashboard","admin");
            if (userid.Equals("techpile") && password.Equals("123"))
            {
                return Content("<script>('welcome admin'); location.href= '/admin/dashboard'</script>");
            }
            else
            {
                return Content("<script>('userid or password is incorrect'); location.href= '/admin/dashboard'</script>");
            }
        }
        public ActionResult emplogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult emplogin( string userid, string password)
        {
            SqlDataAdapter adapter = new SqlDataAdapter($"select * from tbl_emplogin where email='{userid}' and password='{password}'", con);
            DataTable data = new DataTable();
            adapter.Fill(data);

            if(data.Rows.Count>0)
            {
                Session["emp"] = userid;
                return RedirectToAction("dashboard", "emp");
            }
            else
            {
                return Content("<script>alert('Invalid Id or Password');location.href='/home/emplogin'</script>");
            }
        }

        public ActionResult application()
        {
            return View();

        }
        public ActionResult services()
        {
            return View();
        }
        public ActionResult profile()
        {
            return View();
        }

    }
}