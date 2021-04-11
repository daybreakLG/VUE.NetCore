/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *Repository提供数据库操作，如果要增加数据库操作请在当前目录下Partial文件夹Bible_Sponsor_TopicRepository编写代码
 */
using VOL.AppManager.IRepositories;
using VOL.Core.BaseProvider;
using VOL.Core.EFDbContext;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Repositories
{
    public partial class Bible_Sponsor_TopicRepository : RepositoryBase<Bible_Sponsor_Topic> , IBible_Sponsor_TopicRepository
    {
    public Bible_Sponsor_TopicRepository(VOLContext dbContext)
    : base(dbContext)
    {

    }
    public static IBible_Sponsor_TopicRepository Instance
    {
      get {  return AutofacContainerModule.GetService<IBible_Sponsor_TopicRepository>(); } }
    }
}
