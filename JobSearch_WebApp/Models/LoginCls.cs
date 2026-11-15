using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class LoginCls
    {
        [Required(ErrorMessage ="Enter a username")]
        public string username { get;set;}
        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password Mismatch")]
        public string con_password { get; set; }
        public string msg { get; set; }

    }
}