using System.Web.Mvc;

namespace TaskManagement.UI.Controllers
{
    public class EmployeesController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.EmployeeId = id;
            return View();
        }
    }
}
