using System;
using System.Collections.Generic;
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
            var getalljobs = dbobj.sp_getalljobs().ToList();
            //var currentjobs = getalljobs.Where(m => m.last_date >= DateTime.Today).ToList();
            ViewBag.alljobs = getalljobs;
            return View();
        }
    }
}