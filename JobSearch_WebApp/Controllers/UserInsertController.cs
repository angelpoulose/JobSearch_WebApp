using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_WebApp.Models;

namespace JobSearch_WebApp.Controllers
{
    public class UserInsertController : Controller
    {
        JobSearchDBEntities dbobj = new JobSearchDBEntities();
        // GET: UserInsert
        public ActionResult UserInsert_pageload()
        {
            List<stclass> stlist = new List<stclass>()
            {
                new stclass{ sid=1,sname="Kerala" },
                new stclass{ sid=2,sname="TamilNadu"},
                new stclass{ sid=3,sname="Karnataka" },
                new stclass{ sid=4,sname="UttarPradesh"},
                new stclass{ sid=5,sname="Telengana" },
                new stclass{ sid=6,sname="Andhra Pradesh"},
                new stclass{ sid=7,sname="Goa" },
                new stclass{ sid=8,sname="Madhya Pradesh"},
            };
            UserInsert obj = new UserInsert();
            ViewBag.AllStates = new SelectList(stlist, "sid", "sname");
            obj.MyQual= QualificationData();
            obj.MySkills = Skills();
            return View(obj);
        }
        public List<checkboxlisthelper> QualificationData()
        {
            List<checkboxlisthelper> qual = new List<checkboxlisthelper>()
            {
                new checkboxlisthelper{Value="SSLC",Text="SSLC",IsChecked=false},
                new checkboxlisthelper{Value="Plus Two",Text="Plus Two",IsChecked=false},
                new checkboxlisthelper{Value="BTech",Text="BTech",IsChecked=false},
                new checkboxlisthelper{Value="BBA",Text="BBA",IsChecked=false},
                new checkboxlisthelper{Value="MBA",Text="MBA",IsChecked=false},
                new checkboxlisthelper{Value="BSC",Text="BSC",IsChecked=false},
                new checkboxlisthelper{Value="MSC",Text="MSC",IsChecked=false},
                new checkboxlisthelper{Value="PolyTechnic diploma",Text="PolyTechnic diploma",IsChecked=false}
            };
            return qual;
        }
        public List<checkboxlisthelper> Skills()
        {
            List<checkboxlisthelper> sks = new List<checkboxlisthelper>()
            {
                new checkboxlisthelper{Value="C#",Text="C#",IsChecked=false},
                new checkboxlisthelper{Value="Python",Text="Python",IsChecked=false},
                new checkboxlisthelper{Value="Java",Text="Java",IsChecked=false},
                new checkboxlisthelper{Value="ASP.NET",Text="ASP.NET",IsChecked=false},
                new checkboxlisthelper{Value="ETL",Text="ETL",IsChecked=false},
                new checkboxlisthelper{Value="MERN",Text="MERN",IsChecked=false},
                new checkboxlisthelper{Value="React",Text="React",IsChecked=false},
                new checkboxlisthelper{Value="MS Excel",Text="MS Excel",IsChecked=false}
            };
            return sks;
        }
        public ActionResult RegisterClick(UserInsert clsobj,HttpPostedFileBase file,FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string filepath = "~/PHS/" + file.FileName;
                    file.SaveAs(Server.MapPath(filepath));
                    clsobj.photo = filepath;
                }
                List<stclass> stlist = new List<stclass>()
            {
                new stclass{ sid=1,sname="Kerala" },
                new stclass{ sid=2,sname="TamilNadu"},
                new stclass{ sid=1,sname="Karnataka" },
                new stclass{ sid=2,sname="UttarPradesh"},
                new stclass{ sid=1,sname="Telengana" },
                new stclass{ sid=2,sname="Andhra Pradesh"},
                new stclass{ sid=1,sname="Goa" },
                new stclass{ sid=2,sname="Madhya Pradesh"},
            };
                
                ViewBag.AllStates = new SelectList(stlist, "sid", "sname");
                int selectedid = Convert.ToInt32(form["ddlstate"]);
                var selectedItem = stlist.FirstOrDefault(c => c.sid == selectedid);
                clsobj.sid = selectedItem.sid;
                clsobj.sname = selectedItem.sname;

                clsobj.MyQual = QualificationData();
                string qual=string.Join(",", clsobj.selectedQual);
                clsobj.qualification = qual;

                clsobj.MySkills = Skills();
                string ski= string.Join(",", clsobj.selectedSkills);
                clsobj.skills = ski;
                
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

                dbobj.sp_User_Insert(reg_id, clsobj.name, clsobj.age, clsobj.email, clsobj.phone, clsobj.gender, clsobj.sname, clsobj.qualification, clsobj.photo, clsobj.exp_years, clsobj.cur_loc, clsobj.skills, "active");
                dbobj.sp_loginInsert(reg_id, clsobj.username, clsobj.password,"user");
                clsobj.msg = "successfully inserted";
                return View("UserInsert_pageload", clsobj);
            }
            else
            {
                List<stclass> stlist = new List<stclass>()
            {
                new stclass{ sid=1,sname="Kerala" },
                new stclass{ sid=2,sname="TamilNadu"},
                new stclass{ sid=1,sname="Karnataka" },
                new stclass{ sid=2,sname="UttarPradesh"},
                new stclass{ sid=1,sname="Telengana" },
                new stclass{ sid=2,sname="Andhra Pradesh"},
                new stclass{ sid=1,sname="Goa" },
                new stclass{ sid=2,sname="Madhya Pradesh"},
            };
                UserInsert obj = new UserInsert();
                ViewBag.AllStates = new SelectList(stlist, "sid", "sname");
                obj.MyQual = QualificationData();
                obj.MySkills = Skills();
                return View("UserInsert_pageload", obj);
            }
        }
    }
}