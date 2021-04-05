/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_LaunchPageController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_LaunchPage")]
    [PermissionTable(Name = "Bible_LaunchPage")]
    public partial class Bible_LaunchPageController : ApiBaseController<IBible_LaunchPageService>
    {
        public Bible_LaunchPageController(IBible_LaunchPageService service)
        : base(service)
        {
        }
    }
}

