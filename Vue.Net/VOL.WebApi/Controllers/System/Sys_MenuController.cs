using Microsoft.AspNetCore.Mvc;

using VOL.Core.Controllers.Basic;
using VOL.Core.Filters;
using VOL.Core.Swagger;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    [Route("api/menu")]
    [ApiController, JWTAuthorize()]
    [ApiGroup(ApiGroupNames.Sys)] //接口分组
    public partial class Sys_MenuController : ApiBaseController<ISys_MenuService>
    {
        private ISys_MenuService _service { get; set; }
        public Sys_MenuController(ISys_MenuService service) :
            base("System", "System", "Sys_Menu", service)
        {
            _service = service;
        } 
    }
}
