using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.TeamFoundation.Dashboards.WebApi;

namespace UsersApp.ViewModels
{
    [Authorize]
    public class DashboardController : Controller

    {
        public IActionResult Dashboard()
        {
            return View();
        }
       
    }

   
}
