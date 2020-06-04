/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("App_Contract",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VOL.Core.Enums;
using VOL.Core.Filters;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Controllers
{
    public partial class App_ContractController
    {

        ///// <summary>
        ///// 生成静态页面
        ///// </summary>
        ///// <param name="news"></param>
        ///// <returns></returns>
        //[HttpPost, Route("createPage")]
        //[ApiActionPermission("App_Contract", ActionPermissionOptions.Add)]
        //public async Task<IActionResult> CreatePage([FromBody]App_Contract contracts)
        //{
        //    return Json(await Service.CreatePage(contracts));
        //}
    }
}
