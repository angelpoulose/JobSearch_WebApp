using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class CompanyInsert
    {
        [Required(ErrorMessage ="enter a name")]
        public string company_name { get; set; }
        [EmailAddress(ErrorMessage = "enter a name")]
        public string company_email { get; set; }
        [RegularExpression(@"^[6-9]\d{9}$",ErrorMessage ="enter a phone number")]
        public long Phone { get; set; }

        public string company_loc { get; set; }
        [Url(ErrorMessage = "Enter a valid website URL")]
        public string website_addr { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password Mismatch")]
        public string con_password { get; set; }
        public string msg { get; set; }
    }
}