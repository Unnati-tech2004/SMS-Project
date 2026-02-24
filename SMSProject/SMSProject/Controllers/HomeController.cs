using SMSProject.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SMSProject.Controllers
{
    public class HomeController : Controller
    {
        DBLayer db = new DBLayer();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Registration(RegistrationModel model)
        {
            int result = db.ExecuteDML("sp_register", new SqlParameter[]
            {
          new SqlParameter("@name", model.name),
          new SqlParameter("@email", model.email),
          new SqlParameter("@password", model.password),
          new SqlParameter("@dob", model.dob),
          new SqlParameter("@gender", model.gender),
          new SqlParameter("@college", model.college),
          new SqlParameter("@course", model.course),
          new SqlParameter("@year", model.year),
          new SqlParameter("@address", model.address),
          new SqlParameter("@action", 1)
            });

            return Json("Data Saved", JsonRequestBehavior.AllowGet);
        }
    }
}