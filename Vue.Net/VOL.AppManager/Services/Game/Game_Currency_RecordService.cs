/*
 *Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,此处任何更改都可能导致被代码生成器覆盖
 *所有业务编写全部应在Partial文件夹下Game_Currency_RecordService与IGame_Currency_RecordService中编写
 */
using VOL.AppManager.IRepositories;
using VOL.AppManager.IServices;
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Services
{
    public partial class Game_Currency_RecordService : ServiceBase<Game_Currency_Record, IGame_Currency_RecordRepository>, IGame_Currency_RecordService, IDependency
    {
        public Game_Currency_RecordService(IGame_Currency_RecordRepository repository)
             : base(repository) 
        { 
           Init(repository);
        }
        public static IGame_Currency_RecordService Instance
        {
           get { return AutofacContainerModule.GetService<IGame_Currency_RecordService>(); }
        }
    }
}
