/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_LaunchPageService与IBible_LaunchPageService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_LaunchPageService : ServiceBase<Bible_LaunchPage, IBible_LaunchPageRepository>
    , IBible_LaunchPageService, IDependency
    {
    public Bible_LaunchPageService(IBible_LaunchPageRepository repository)
    : base(repository)
    {
    Init(repository);
    }
    public static IBible_LaunchPageService Instance
    {
      get { return AutofacContainerModule.GetService<IBible_LaunchPageService>(); } }
    }
 }
