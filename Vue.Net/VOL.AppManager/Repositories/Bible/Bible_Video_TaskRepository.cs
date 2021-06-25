/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *Repository提供数据库操作，如果要增加数据库操作请在当前目录下Partial文件夹Bible_Video_TaskRepository编写代码
 */
using VOL.AppManager.IRepositories;
using VOL.Core.BaseProvider;
using VOL.Core.EFDbContext;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Repositories
{
    public partial class Bible_Video_TaskRepository : RepositoryBase<Bible_Video_Task> , IBible_Video_TaskRepository
    {
    public Bible_Video_TaskRepository(VOLContext dbContext)
    : base(dbContext)
    {

    }
    public static IBible_Video_TaskRepository Instance
    {
      get {  return AutofacContainerModule.GetService<IBible_Video_TaskRepository>(); } }
    }
}
