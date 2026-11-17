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
        [Required(ErrorMessage = "Enter a password")]
        public string password { get; set; }
        public string msg { get; set; }

    }
}