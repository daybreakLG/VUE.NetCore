/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Game_Launch",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using VOL.Core.ObjectActionValidator;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Controllers
{
    public partial class Game_LaunchController
    {
        //[HttpGet, Route("Settlement")]
        // [ApiActionPermission]
        //通过ObjectGeneralValidatorFilter校验参数，不再需要if esle判断OldPwd与NewPwd参数
        //[ObjectGeneralValidatorFilter(ValidatorGeneral.OldPwd, ValidatorGeneral.NewPwd)]
        [HttpGet, Route("Settlement"), AllowAnonymous]
        public async Task<IActionResult> Settlement(int id)
        {
            return Json(await Service.Settlement(id));
        }
    }
}
