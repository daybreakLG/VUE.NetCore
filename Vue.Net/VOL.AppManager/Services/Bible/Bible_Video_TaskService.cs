/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_Video_TaskService与IBible_Video_TaskService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_Video_TaskService : ServiceBase<Bible_Video_Task, IBible_Video_TaskRepository>
    , IBible_Video_TaskService, IDependency
    {
    public Bible_Video_TaskService(IBible_Video_TaskRepository repository)
    : base(repository)
    {
    Init(repository);
    }
    public static IBible_Video_TaskService Instance
    {
      get { return AutofacContainerModule.GetService<IBible_Video_TaskService>(); } }
    }
 }
