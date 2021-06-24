/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Bible_Mall_OrderService与IBible_Mall_OrderService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Bible_Mall_OrderService : ServiceBase<Bible_Mall_Order, IBible_Mall_OrderRepository>
    , IBible_Mall_OrderService, IDependency
    {
    public Bible_Mall_OrderService(IBible_Mall_OrderRepository repository)
    : base(repository)
    {
    Init(repository);
    }
    public static IBible_Mall_OrderService Instance
    {
      get { return AutofacContainerModule.GetService<IBible_Mall_OrderService>(); } }
    }
 }
