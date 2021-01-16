/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Game_Purchase_SettingsService与IGame_Purchase_SettingsService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Game_Purchase_SettingsService : ServiceBase<Game_Purchase_Settings, IGame_Purchase_SettingsRepository>, IGame_Purchase_SettingsService, IDependency
    {
        public Game_Purchase_SettingsService(IGame_Purchase_SettingsRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IGame_Purchase_SettingsService Instance
        {
           get { return AutofacContainerModule.GetService<IGame_Purchase_SettingsService>(); }
        }
    }
}
