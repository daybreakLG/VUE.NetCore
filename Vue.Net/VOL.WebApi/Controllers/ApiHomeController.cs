using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using VOL.Core.EFDbContext;
using Microsoft.AspNetCore.Authorization;

namespace VOL.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [AllowAnonymous]
    public class ApiHomeController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return new RedirectResult("/swagger/");
        }

    }
}