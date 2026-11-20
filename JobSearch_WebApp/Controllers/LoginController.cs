using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;
namespace JobSearch_WebApp.Controllers
{
    public class LoginController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult user_pageload()
        {
            return View();
        }
        public ActionResult company_Pageload()
        {
            return View();
        }
        public ActionResult Login_Click(LoginCls clsobj)
        {
            if (ModelState.IsValid)
            {
            int? countid = dbobj.sp_count_id(clsobj.username, clsobj.password).FirstOrDefault();
            if (countid == 1)
            {
                int? getid = dbobj.sp_get_id(clsobj.username, clsobj.password).FirstOrDefault();
                Session["reg_id"] = getid;
                string logtype = dbobj.sp_log_type(clsobj.username, clsobj.password).FirstOrDefault();
                if (logtype == "user")
                {
                    return RedirectToAction("getalljob_Index", "getalljob");
                }
                else
                {
                    return RedirectToAction("company_Pageload");
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.msg = "Invalid username and password";
                return View("Login_Pageload", clsobj);
            }
            }
            return View("Login_Pageload", clsobj);
        }
    }
}