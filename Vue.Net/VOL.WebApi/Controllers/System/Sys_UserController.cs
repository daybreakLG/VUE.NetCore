
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.Entity.DomainModels;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    /// <summary>
    /// 用户管理
    /// </summary>
    [Route("api/Sys_User")]
    [PermissionTable(Name = "Sys_User")] 
    public partial class Sys_UserController : ApiBaseController<ISys_UserService>
    {
        /// <summary>
        /// 用户管理2
        /// </summary>
        /// <param name="service"></param>
        public Sys_UserController(ISys_UserService service)
        : base("System", "System", "Sys_User", service)
        {
            //, IMemoryCache cache
        }
    }
}
