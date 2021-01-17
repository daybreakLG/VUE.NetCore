/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Game_CurrencyService与IGame_CurrencyService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Game_CurrencyService : ServiceBase<Game_Currency, IGame_CurrencyRepository>, IGame_CurrencyService, IDependency
    {
        public Game_CurrencyService(IGame_CurrencyRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IGame_CurrencyService Instance
        {
           get { return AutofacContainerModule.GetService<IGame_CurrencyService>(); }
        }
    }
}
