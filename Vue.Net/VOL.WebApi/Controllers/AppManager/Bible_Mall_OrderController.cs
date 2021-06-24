/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_Mall_OrderController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_Mall_Order")]
    [PermissionTable(Name = "Bible_Mall_Order")]
    public partial class Bible_Mall_OrderController : ApiBaseController<IBible_Mall_OrderService>
    {
        public Bible_Mall_OrderController(IBible_Mall_OrderService service)
        : base(service)
        {
        }
    }
}

