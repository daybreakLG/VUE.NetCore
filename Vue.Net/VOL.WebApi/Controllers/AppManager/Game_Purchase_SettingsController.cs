/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Game_Purchase_SettingsController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Game_Purchase_Settings")]
    [PermissionTable(Name = "Game_Purchase_Settings")]
    public partial class Game_Purchase_SettingsController : ApiBaseController<IGame_Purchase_SettingsService>
    {
        public Game_Purchase_SettingsController(IGame_Purchase_SettingsService service)
        : base(service)
        {
        }
    }
}

