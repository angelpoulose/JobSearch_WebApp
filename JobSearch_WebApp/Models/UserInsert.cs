using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_WebApp.Models
{
    public class stclass
    {
        public int sid { get; set; }
        public string sname { get; set; }
    }
    public class checkboxlisthelper
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }
    public class UserInsert
    {
        public int sid { get; set; }
        public string sname { get; set; }
        public string[] selectedQual { get; set; }
        public List<checkboxlisthelper> MyQual { get; set; }
        public List<checkboxlisthelper> MySkills { get; set; }
        public string[] selectedSkills { get; set; }
        [Required(ErrorMessage ="Enter a name")]
        public string name { get; set; }
        [Range(18,50,ErrorMessage = "Enter age between 18 and 50")]
        public int age { get; set; }
        [EmailAddress(ErrorMessage = "Enter valid email address")]
        public string email { get; set; }
        [RegularExpression(@"^[6-9]\d{9}$",ErrorMessage ="enter valid phone number")]
        public long phone { get; set; }
        public string gender { get; set; }
        public string state { get; set; }
        public string district { get; set; }
        public string qualification { get; set; }
        public string photo { get; set; }
        public int exp_years { get; set; }
        public string cur_loc { get; set; }
        public string skills { get; set; }
        public string status { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password Mismatch")]
        public string con_password { get; set; }
        public string msg { get; set; }
    }
}