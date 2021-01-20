/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Game_Purchase",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using VOL.Core.Filters;
using VOL.Core.ObjectActionValidator;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Controllers
{
    public partial class Game_PurchaseController
    {

        //[HttpPost, HttpGet, Route("Add"), AllowAnonymous]
        //[ObjectModelValidatorFilter(ValidatorModel.Login)]
        //public async Task<IActionResult> Add([FromBody] LoginInfo loginInfo)
        //{
        //    return Json(await Service.Login(loginInfo));
        //}

        //[HttpPost, Route("Add")]
        //[ApiActionPermission]
        ////通过ObjectGeneralValidatorFilter校验参数，不再需要if esle判断OldPwd与NewPwd参数
        //[ObjectGeneralValidatorFilter(ValidatorGeneral.OldPwd, ValidatorGeneral.NewPwd)]
        //public override async Task<IActionResult> Add(string oldPwd, string newPwd)
        //{
        //    return Json(await Service.Add(oldPwd, newPwd));
        //}

    }
}
