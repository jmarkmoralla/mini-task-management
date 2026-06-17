using System.Web.Mvc;

namespace TaskManagement.UI.Controllers
{
    public class TasksController : Controller
    {
        public ActionResult Index()
        {
            return View("Tasks");
        }

        public ActionResult Create()
        {
            return View("CreateTask");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.TaskId = id;
            return View("EditTask");
        }

        public ActionResult Details(int id)
        {
            ViewBag.TaskId = id;
            return View("TaskDetails");
        }
    }
}