/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹Game_CurrencyController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/Game_Currency")]
    [PermissionTable(Name = "Game_Currency")]
    public partial class Game_CurrencyController : ApiBaseController<IGame_CurrencyService>
    {
        public Game_CurrencyController(IGame_CurrencyService service)
        : base(service)
        {
        }
    }
}

