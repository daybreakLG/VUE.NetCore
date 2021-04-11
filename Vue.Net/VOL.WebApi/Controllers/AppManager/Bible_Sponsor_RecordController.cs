/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Bible_Sponsor_RecordController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Bible_Sponsor_Record")]
    [PermissionTable(Name = "Bible_Sponsor_Record")]
    public partial class Bible_Sponsor_RecordController : ApiBaseController<IBible_Sponsor_RecordService>
    {
        public Bible_Sponsor_RecordController(IBible_Sponsor_RecordService service)
        : base(service)
        {
        }
    }
}

