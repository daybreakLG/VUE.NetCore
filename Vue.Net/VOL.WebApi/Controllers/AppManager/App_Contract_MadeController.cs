/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果要增加方法请在当前目录下Partial文件夹App_Contract_MadeController编写
 */
using Microsoft.AspNetCore.Mvc;
using VOL.Core.Controllers.Basic;
using VOL.Entity.AttributeManager;
using VOL.AppManager.IServices;
namespace VOL.AppManager.Controllers
{
    [Route("api/App_Contract_Made")]
    [PermissionTable(Name = "App_Contract_Made")]
    public partial class App_Contract_MadeController : ApiBaseController<IApp_Contract_MadeService>
    {
        public App_Contract_MadeController(IApp_Contract_MadeService service)
        : base(service)
        {
        }
    }
}

