/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Game_Currency_RecordController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Game_Currency_Record")]
    [PermissionTable(Name = "Game_Currency_Record")]
    public partial class Game_Currency_RecordController : ApiBaseController<IGame_Currency_RecordService>
    {
        public Game_Currency_RecordController(IGame_Currency_RecordService service)
        : base(service)
        {
        }
    }
}

