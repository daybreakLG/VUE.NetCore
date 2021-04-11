/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_ResourceController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_Resource")]
    [PermissionTable(Name = "Bible_Resource")]
    public partial class Bible_ResourceController : ApiBaseController<IBible_ResourceService>
    {
        public Bible_ResourceController(IBible_ResourceService service)
        : base(service)
        {
        }
    }
}

