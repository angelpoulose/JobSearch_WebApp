using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;
namespace JobSearch_WebApp.Controllers
{
    public class JobInsertController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: JobInsert
        public ActionResult JobInsert_pageload()
        {
            return View();
        }
        public ActionResult JobInsert_Click(JobPostInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                int company_id = Convert.ToInt32(Session["reg_id"]);
                clsobj.posted_date = DateTime.Now;
                dbobj.sp_InsertJob(company_id, clsobj.Job_title, clsobj.Job_desc, clsobj.Job_loc, clsobj.Job_type, clsobj.min_salary, clsobj.max_salary, clsobj.experience_required, clsobj.Qualification, clsobj.Skills, clsobj.posted_date, clsobj.last_date, "active");
                clsobj.msg = "successfully inserted";
                return View("JobInsert_pageload", clsobj);
            }
            return View("JobInsert_pageload", clsobj);
        }
    }
}