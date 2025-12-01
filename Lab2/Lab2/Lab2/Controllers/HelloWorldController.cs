using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Lab2.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        
        //GET: /HelloWorld/
        /*public string Index()
        {
            return "This is my <b>default</b> action...";
        }*/
        //
        //GET: /HelloWorld/Welcome/
       
        public IActionResult Welcome(string name,int numtimes = 4)
        {
            ViewData["Message"] = "Hello " + name;
            ViewData["numtimes"] = numtimes;
            return View();
        }
    }

}
