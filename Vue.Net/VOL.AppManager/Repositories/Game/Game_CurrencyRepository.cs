/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *Repository提供数据库操作，如果要增加数据库操作请在当前目录下Partial文件夹Game_CurrencyRepository编写代码
 */
using VOL.AppManager.IRepositories;
using VOL.Core.BaseProvider;
using VOL.Core.EFDbContext;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Repositories
{
    public partial class Game_CurrencyRepository : RepositoryBase<Game_Currency> , IGame_CurrencyRepository
    {
    public Game_CurrencyRepository(VOLContext dbContext)
    : base(dbContext)
    {

    }
    public static IGame_CurrencyRepository Instance
    {
      get {  return AutofacContainerModule.GetService<IGame_CurrencyRepository>(); } }
    }
}
