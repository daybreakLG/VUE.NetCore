using Microsoft.AspNetCore.Mvc; 
using VOL.Core.Controllers.Basic;
using VOL.Core.Swagger;
using VOL.Entity.AttributeManager;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    [Route("api/Sys_Role")]
    [PermissionTable(Name = "Sys_Role")]
    [ApiGroup(ApiGroupNames.Sys)] //接口分组
    public partial class Sys_RoleController : ApiBaseController<ISys_RoleService>
    {
        public Sys_RoleController(ISys_RoleService service)
        : base("System", "System", "Sys_Role", service)
        {

        }
    }
}


