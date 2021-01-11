/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Game_LaunchController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Game_Launch")]
    [PermissionTable(Name = "Game_Launch")]
    public partial class Game_LaunchController : ApiBaseController<IGame_LaunchService>
    {
        public Game_LaunchController(IGame_LaunchService service)
        : base(service)
        {
        }
    }
}

