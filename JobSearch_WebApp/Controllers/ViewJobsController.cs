using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearch_WebApp.Controllers
{
    public class ViewJobsController : Controller
    {
        // GET: ViewJobs
        public ActionResult Index()
        {
            return View();
        }
        
    }
}