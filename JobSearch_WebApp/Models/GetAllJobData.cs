using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class JobSearch
    {
        public JobSearch()
        {
            selectjob = new List<jobdisplay>();
            insertse = new jobdisplay();
        }
        public jobdisplay insertse { get; set; }
        public List<jobdisplay> selectjob { get; set; }
    }
    public class jobdisplay
    {
        public int jobid { get; set; }
        public int? companyid { get; set; }
        public string companyname { get; set; }
        public string jobtitle { get; set; }
        public string job_desc { get; set; }
        public string job_loc { get; set; }
        public string job_type { get; set; }
        public decimal? min_salary { get; set; }
        public decimal? max_salary { get; set; }
        public string exp_required { get; set; }
        public string qual { get; set; }
        public string skills { get; set; }
        public string posted_date { get; set; }
        public string last_date { get; set; }
        public string job_status { get; set; }
    }
    //public class jobsearch
    //{
    //    public string job_skills { get; set; }
    //    public string job_exp { get; set; }
    //    public string job_loc { get; set; }
    //}
}