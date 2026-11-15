using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;
namespace JobSearch_WebApp.Controllers
{
    public class CompanyInsertController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: CompanyInsert
        public ActionResult Company_Insert_pageload()
        {
            return View();
        }
        public ActionResult RegisterClick(CompanyInsert clsobj)
        {
            if (ModelState.IsValid)
            {
                var maxid = dbobj.sp_max_id().FirstOrDefault();
                int mid = Convert.ToInt32(maxid);
                int reg_id = 0;
                if (mid == 0)
                {
                    reg_id = 1;
                }
                else
                {
                    reg_id = mid + 1;
                }
                dbobj.sp_company_Insert(reg_id, clsobj.company_name, clsobj.company_email, clsobj.Phone, clsobj.company_loc, clsobj.website_addr, "active");
                dbobj.sp_loginInsert(reg_id, clsobj.username, clsobj.password,"company");
                clsobj.msg = "successfully inserted";
            }
            else
            {
                return View("Company_Insert_pageload", clsobj);
            }
            ModelState.Clear();
            return View("Company_Insert_pageload", clsobj);
        }
    }
}