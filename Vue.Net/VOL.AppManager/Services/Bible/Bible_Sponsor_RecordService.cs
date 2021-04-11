/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_Sponsor_RecordService与IBible_Sponsor_RecordService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_Sponsor_RecordService : ServiceBase<Bible_Sponsor_Record, IBible_Sponsor_RecordRepository>
    , IBible_Sponsor_RecordService, IDependency
    {
    public Bible_Sponsor_RecordService(IBible_Sponsor_RecordRepository repository)
    : base(repository)
    {
    Init(repository);
    }
    public static IBible_Sponsor_RecordService Instance
    {
      get { return AutofacContainerModule.GetService<IBible_Sponsor_RecordService>(); } }
    }
 }
