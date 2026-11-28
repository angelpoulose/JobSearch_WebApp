using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearch_WebApp.Controllers
{
    public class EditJobController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: EditJob
        public ActionResult EditJob_Index()
        {
            int cid = Convert.ToInt32(Session["reg_id"]);
            dbobj.sp_updateJobStatus(DateTime.Today);
            var getalljobs = dbobj.sp_getalljobsUsingCid(cid).ToList();
            ViewBag.alljobsofcompany = getalljobs;
            return View();
        }
        public ActionResult EditJobStatus_click(int jid)
        {
            dbobj.sp_updateJobStatusbycompany(jid);
            TempData["msg"] = "updated";
            return RedirectToAction("EditJob_Index");
        }
        }
}