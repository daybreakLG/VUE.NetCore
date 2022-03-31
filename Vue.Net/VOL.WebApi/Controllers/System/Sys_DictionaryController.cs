using Microsoft.AspNetCore.Mvc;

using VOL.Core.Controllers.Basic;
using VOL.Core.Swagger;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    //[Route("api/Sys_Dictionary")]
    [Route("api/Sys_Dictionary")]
    [ApiGroup(ApiGroupNames.Sys)] //接口分组
    public partial class Sys_DictionaryController : ApiBaseController<ISys_DictionaryService>
    {
        public Sys_DictionaryController(ISys_DictionaryService service)
        : base("System", "System", "Sys_Dictionary", service)
        {
        }
    }
}
