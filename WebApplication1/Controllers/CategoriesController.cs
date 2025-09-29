using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Reading()
        {
            var data = context.Categories.ToList();
            return View("index",data);
        }

        public ViewResult Details(int id)
        {
            var data = context.Categories.Find(id);
            return View("Details",data);
        }
    }
}
