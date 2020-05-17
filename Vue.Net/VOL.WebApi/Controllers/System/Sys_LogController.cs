using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VOL.Core.Controllers.Basic;
using VOL.Entity.DomainModels;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/Sys_Log")]
    public partial class Sys_LogController : ApiBaseController<ISys_LogService>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        public Sys_LogController(ISys_LogService service)
        : base("System", "System", "Sys_Log", service)
        { 

        }
    }
}
