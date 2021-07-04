/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_ResourceService与IBible_ResourceService中编写
 */
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;
using System.Linq;

using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.AppManager.Repositories;
using VOL.Core.BaseProvider;
using VOL.Core.Enums;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_ResourceService : ServiceBase<Bible_Resource, IBible_ResourceRepository>
    , IBible_ResourceService, IDependency
    {
        public Bible_ResourceService(IBible_ResourceRepository repository) : base(repository)
        {
            Init(repository);
        }
        public static IBible_ResourceService Instance
        {
            get { return AutofacContainerModule.GetService<IBible_ResourceService>(); }
        }

      

    }
}
