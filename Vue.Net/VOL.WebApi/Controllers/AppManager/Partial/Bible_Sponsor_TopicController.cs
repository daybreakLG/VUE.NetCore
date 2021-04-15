/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Bible_Sponsor_Topic",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using VOL.Entity.DomainModels;
using VOL.AppManager.IServices;
using VOL.Core.Enums;
using VOL.Core.Filters;

namespace VOL.AppManager.Controllers
{
    public partial class Bible_Sponsor_TopicController
    {
        private readonly IBible_Sponsor_TopicService _service;//访问业务代码
        private readonly IHttpContextAccessor _httpContextAccessor;

        [ActivatorUtilitiesConstructor]
        public Bible_Sponsor_TopicController(IBible_Sponsor_TopicService service, IHttpContextAccessor httpContextAccessor)
        : base(service)
        {
            _service = service;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="news"></param>
        /// <returns></returns>
        [HttpPost, Route("createPage")]
        [ApiActionPermission("Bible_Sponsor_Topic", ActionPermissionOptions.Add)]
        public async Task<IActionResult> CreatePage([FromBody] Bible_Sponsor_Topic news)
        {
            return Json(await Service.CreatePage(news));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sysTableInfo"></param>
        /// <returns></returns>
        //[Route("CreatePage")]
        //public async Task<ActionResult> CreatePage([ModelBinder] Bible_Sponsor_Topic sysTableInfo)
        //{
        //    return Content(await Task.Run(() => _service.CreatePage(sysTableInfo)));
        //}
    }
}
