/*
*所有关于Game_Launch类的业务代码接口应在此处编写
*/
using VOL.Core.BaseProvider;
using VOL.Entity.DomainModels;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace VOL.AppManager.IServices
{
    public partial interface IGame_LaunchService
    {

        Task<WebResponseContent> Settlement(int id);

    }
}
