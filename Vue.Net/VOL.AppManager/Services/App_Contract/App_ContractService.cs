/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下App_ContractService与IApp_ContractService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class App_ContractService : ServiceBase<App_Contract, IApp_ContractRepository>, IApp_ContractService, IDependency
    {
        public App_ContractService(IApp_ContractRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IApp_ContractService Instance
        {
           get { return AutofacContainerModule.GetService<IApp_ContractService>(); }
        }
    }
}
