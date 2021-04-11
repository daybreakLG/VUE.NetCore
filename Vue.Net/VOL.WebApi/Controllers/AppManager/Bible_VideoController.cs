/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_VideoController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_Video")]
    [PermissionTable(Name = "Bible_Video")]
    public partial class Bible_VideoController : ApiBaseController<IBible_VideoService>
    {
        public Bible_VideoController(IBible_VideoService service)
        : base(service)
        {
        }
    }
}

