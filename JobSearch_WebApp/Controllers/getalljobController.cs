using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;
namespace JobSearch_WebApp.Controllers
{
    public class getalljobController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: getalljob
        public ActionResult getalljob_Index()
        {
            dbobj.sp_updateJobStatus(DateTime.Today);
            return View(GetJobList());
        }
        public JobSearch GetJobList()
        {
            var joblists = new JobSearch();
            List<string> lst = new List<string>();
            var job = dbobj.sp_getalljobs().ToList();
            foreach (var j in job)
            {
                var jobobj = new jobdisplay();

                jobobj.jobid = j.Job_id;
                jobobj.companyid = j.company_id;
                var company = dbobj.Company_table.Find(j.company_id);
                jobobj.companyname = company.company_name;
                jobobj.jobtitle = j.Job_title;
                jobobj.job_desc = j.Job_desc;
                jobobj.job_loc = j.Job_loc;
                jobobj.job_type = j.Job_type;
                jobobj.min_salary = j.min_salary;
                jobobj.max_salary = j.max_salary;
                jobobj.exp_required = j.experience_required;
                jobobj.qual = j.Qualification;
                jobobj.skills = j.Skills;
                jobobj.posted_date = Convert.ToDateTime(j.posted_date).ToString("yyyy-MM-dd");
                jobobj.last_date = Convert.ToDateTime(j.last_date).ToString("yyyy-MM-dd");

                joblists.selectjob.Add(jobobj);
            }
            return joblists;
        }

      
            public ActionResult searchjobclick(JobSearch clsobj)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.exp_required))
            {
                qry += " and experience_required like '%" + clsobj.insertse.exp_required + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.skills))
            {
                qry += " and Skills like '%" + clsobj.insertse.skills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.job_loc))
            {
                qry += " and Job_loc like '%" + clsobj.insertse.job_loc + "%'";
            }
            return View("getalljob_Index", getdata(clsobj, qry));

        }
        private JobSearch getdata(JobSearch clsobj, string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_jobsearch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                var joblist = new JobSearch();

                while (dr.Read())
                {
                    var jobcls = new jobdisplay();

                    jobcls.jobid = Convert.ToInt32(dr["Job_id"].ToString());
                    jobcls.companyid = Convert.ToInt32(dr["company_id"].ToString());
                    int cid = Convert.ToInt32(dr["company_id"]);

                    var company = dbobj.Company_table.Find(cid);

                    jobcls.companyname = company.company_name;
                    jobcls.jobtitle = dr["Job_title"].ToString();
                    jobcls.job_desc = dr["Job_desc"].ToString();
                    jobcls.job_loc = dr["Job_loc"].ToString();
                    jobcls.job_type = dr["Job_type"].ToString();
                    jobcls.min_salary = Convert.ToDecimal(dr["min_salary"]);
                    jobcls.max_salary = Convert.ToDecimal(dr["max_salary"]);
                    jobcls.qual = dr["Qualification"].ToString();
                    jobcls.exp_required = dr["experience_required"].ToString();
                    jobcls.skills = dr["Skills"].ToString();
                    jobcls.posted_date = Convert.ToDateTime(dr["posted_date"]).ToString("yyyy-MM-dd");
                    jobcls.last_date = Convert.ToDateTime(dr["last_date"]).ToString("yyyy-MM-dd");

                    joblist.selectjob.Add(jobcls);
                }

                con.Close();
                return joblist;
            }
        }
        }
    }