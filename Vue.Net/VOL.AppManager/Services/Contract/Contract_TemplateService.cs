/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Contract_TemplateService与IContract_TemplateService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Contract_TemplateService : ServiceBase<Contract_Template, IContract_TemplateRepository>, IContract_TemplateService, IDependency
    {
        public Contract_TemplateService(IContract_TemplateRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IContract_TemplateService Instance
        {
           get { return AutofacContainerModule.GetService<IContract_TemplateService>(); }
        }
    }
}
