/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Bible_Topic",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using VOL.Entity.DomainModels;
using VOL.AppManager.IServices;
using VOL.Core.Filters;
using VOL.Core.Enums;

namespace VOL.AppManager.Controllers
{
    public partial class Bible_TopicController
    {
        private readonly IBible_TopicService _service;//访问业务代码
        private readonly IHttpContextAccessor _httpContextAccessor;

        [ActivatorUtilitiesConstructor]
        public Bible_TopicController(
            IBible_TopicService service,
            IHttpContextAccessor httpContextAccessor
        )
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
        [ApiActionPermission("Bible_Topic", ActionPermissionOptions.Add)]
        public async Task<IActionResult> CreatePage([FromBody] Bible_Topic news)
        {
            return Json(await Service.CreatePage(news));
        }

    }
}
