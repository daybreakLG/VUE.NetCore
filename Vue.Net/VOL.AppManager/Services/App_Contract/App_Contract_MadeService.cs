/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下App_Contract_MadeService与IApp_Contract_MadeService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class App_Contract_MadeService : ServiceBase<App_Contract_Made, IApp_Contract_MadeRepository>, IApp_Contract_MadeService, IDependency
    {
        public App_Contract_MadeService(IApp_Contract_MadeRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IApp_Contract_MadeService Instance
        {
           get { return AutofacContainerModule.GetService<IApp_Contract_MadeService>(); }
        }
    }
}
