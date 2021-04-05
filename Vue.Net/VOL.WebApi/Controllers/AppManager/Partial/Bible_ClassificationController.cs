/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Bible_Classification",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

using System.Threading.Tasks;

using VOL.AppManager.IServices;
using VOL.Core.Enums;
using VOL.Core.Filters;

namespace VOL.AppManager.Controllers
{
    public partial class Bible_ClassificationController
    {
        private readonly IBible_ClassificationService _service;//访问业务代码
        private readonly IHttpContextAccessor _httpContextAccessor;

        [ActivatorUtilitiesConstructor]
        public Bible_ClassificationController(
            IBible_ClassificationService service,
            IHttpContextAccessor httpContextAccessor
        )
        : base(service)
        {
            _service = service;
            _httpContextAccessor = httpContextAccessor;
        }

        //

        /// <summary>
        /// 获取当前角色下的所有角色 
        /// </summary>
        /// <returns></returns>
        //[HttpPost, Route("getChildTopic")]
        //[ApiActionPermission(ActionPermissionOptions.Search)]
        //public IActionResult GetUserChildRoles()
        //{
        //    int roleId = UserContext.Current.RoleId;
        //    var data = RoleContext.GetAllChildren(UserContext.Current.RoleId);

        //    //if (UserContext.Current.IsSuperAdmin)
        //    //{
        //    //    return Json(WebResponseContent.Instance.OK(null, data));
        //    //}
        //    //不是超级管理，将自己的角色查出来，在树形菜单上作为根节点
        //    var self = IBible_ClassificationRepository.Instance.FindAsIQueryable(x => x.Role_Id == roleId)
        //         .Select(s => new VOL.Core.UserManager.RoleNodes()
        //         {
        //             Id = s.Role_Id,
        //             ParentId = 0,//将自己的角色作为root节点
        //             RoleName = s.RoleName
        //         }).ToList();
        //    data.AddRange(self);
        //    return Json(WebResponseContent.Instance.OK(null, data));
        //}
        [HttpGet, Route("getChildTopic")]
        [ApiActionPermission(ActionPermissionOptions.Search)]
        public async Task<IActionResult> GetChildTopic(int type)
        {
            return Json(await Service.GetChildTopic(type));
        }
    }
}
