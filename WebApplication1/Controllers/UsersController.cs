using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult GetAll()
        {
            List<string> users = new List<string>()
       {

           "ahmad","ihab","khalid"

       };

         
            return View("index", users);
        }
    }
}
