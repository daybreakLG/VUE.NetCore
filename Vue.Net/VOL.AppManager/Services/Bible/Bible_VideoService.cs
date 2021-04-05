/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_VideoService与IBible_VideoService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_VideoService : ServiceBase<Bible_Video, IBible_VideoRepository>
    , IBible_VideoService, IDependency
    {
    public Bible_VideoService(IBible_VideoRepository repository)
    : base(repository)
    {
    Init(repository);
    }
    public static IBible_VideoService Instance
    {
      get { return AutofacContainerModule.GetService<IBible_VideoService>(); } }
    }
 }
