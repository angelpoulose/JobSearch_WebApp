using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;
namespace JobSearch_WebApp.Controllers
{
    public class AddApplicationController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: AddApplication
        public ActionResult Applicationload(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["Jid"] = jid;
            TempData["jid"] = jid;
            ObjectParameter op = new ObjectParameter("status", typeof(int));
            int userid = Convert.ToInt32(Session["reg_id"]);
            int jobid = Convert.ToInt32(Session["Jid"]);
            dbobj.sp_CountUserAppliedJobWithID(userid, jobid, op);
            int countapply = Convert.ToInt32(op.Value);
            if (countapply == 1)
            {
                ViewBag.isapplied = countapply;
            }
            return View(getdata());
        }
        public ActionResult Applicationclick(HttpPostedFileBase file, ApplicationCls clsobj)
        {
            if (ModelState.IsValid)
            {

                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/ApplicationResume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);

                    var fullpath = Path.Combine("~/ApplicationResume", fname);
                    clsobj.resume = fullpath;
                }

                DateTime currentDate = DateTime.Today;
                clsobj.applied_date = currentDate;
                clsobj.user_id = Convert.ToInt32(Session["reg_id"]);
                clsobj.cid = Convert.ToInt32(TempData["cid"]);
                int jobid = Convert.ToInt32(Session["Jid"]);
                dbobj.sp_PostApplication(clsobj.user_id, jobid,clsobj.cid, clsobj.resume, clsobj.applied_date, "apply");

                TempData["Message"] = "application submited";
                //return RedirectToAction("jobviewpageload", "JobView");
                return RedirectToAction("getalljob_Index", "getalljob");
            }
            else
            {
                return View("Applicationload", clsobj);
            }
        }
        private ApplicationCls getdata()
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetJobDatawithID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@jid", TempData["jid"]);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new ApplicationCls();
                while (dr.Read())
                {
                    var jobcls = new jobdetails();
                    jobcls.CompanyidFK = Convert.ToInt32(dr["company_id"].ToString());
                    jobcls.JobTittle = dr["Job_title"].ToString();
                    jobcls.Jobdescription = dr["Job_desc"].ToString();
                    jobcls.jobtypename = dr["Job_type"].ToString();
                    jobcls.JobExperience = dr["experience_required"].ToString();
                    jobcls.JobSkills = dr["Skills"].ToString();
                    jobcls.min_salary = dr["min_salary"].ToString();
                    jobcls.max_salary = dr["max_salary"].ToString();
                    jobcls.Jobenddate = Convert.ToDateTime(dr["last_date"].ToString());
                    jobcls.JobLocation = dr["Job_loc"].ToString();

                    joblist.selectjobdetails.Add(jobcls);
                }
                con.Close();
                return joblist;
            }
        }
        
    }
}