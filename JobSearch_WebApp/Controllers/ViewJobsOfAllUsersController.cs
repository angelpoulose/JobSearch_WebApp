using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearch_WebApp.Controllers
{
    public class ViewJobsOfAllUsersController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: ViewJobsOfAllUsers
        public ActionResult ViewAllJobsOfAll_Index()
        {
            int cid = Convert.ToInt32(Session["reg_id"]);
            var getdata = dbobj.sp_getallapplicationsForCompany2(cid).ToList();
            ViewBag.getallapplications = getdata;
            return View();
        }
        public ActionResult ViewResume(int id)
        {
            var data = dbobj.Job_ApplicationTable
                .FirstOrDefault(a => a.Application_id == id);

            if (data == null)
            {
                return HttpNotFound();
            }

            string path = Server.MapPath(data.resume);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            return File(path, "application/pdf");
        }
    }
}