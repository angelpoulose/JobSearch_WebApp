using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class ApplicationCls
    {
        public ApplicationCls()
        {
            selectjobdetails = new List<jobdetails>();
        }

        public List<jobdetails> selectjobdetails { get; set; }
        public int user_id { get; set; }
        public int job_id { get; set; }
        public int cid { get; set; }
        public string resume { get; set; }
        public DateTime applied_date { get; set; }
        

    }
    public class jobdetails
    {
        public int CompanyidFK { get; set; }
        public string JobTittle { get; set; }
        public string Jobdescription { get; set; }
        public string jobtypename { get; set; }
        public string JobExperience { get; set; }
        public string JobSkills { get; set; }
        public string min_salary { get; set; }
        public string max_salary { get; set; }
        public DateTime Jobenddate { get; set; }
        public string JobLocation { get; set; }
    }
}