/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_ClassificationController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
using VOL.Core.Filters;

namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_Classification")]
    [PermissionTable(Name = "Bible_Classification")]
    public partial class Bible_ClassificationController : ApiBaseController<IBible_ClassificationService>
    {
        public Bible_ClassificationController(IBible_ClassificationService service)
        : base(service)
        {
           
        }
    }
}

