using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class JobPostInsertCls
    {
        [Required(ErrorMessage = "Enter job title")]
        public string Job_title { get; set; }

        [Required(ErrorMessage = "Enter job description")]
        public string Job_desc { get; set; }

        [Required(ErrorMessage = "Enter job location")]
        public string Job_loc { get; set; }

        [Required(ErrorMessage = "Select job type")]
        public string Job_type { get; set; }

        public decimal min_salary { get; set; }

        public decimal max_salary { get; set; }

        public string experience_required { get; set; }

        public string Qualification { get; set; }

        public string Skills { get; set; }

        public DateTime posted_date { get; set; }

        public DateTime last_date { get; set; }

        public string msg { get; set; }
    }
}