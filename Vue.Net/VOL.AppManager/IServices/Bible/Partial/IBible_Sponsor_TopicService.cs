/*
*所有关于Bible_Sponsor_Topic类的业务代码接口应在此处编写
*/
using VOL.Core.BaseProvider;
using VOL.Entity.DomainModels;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace VOL.AppManager.IServices
{
    public partial interface IBible_Sponsor_TopicService
    {
        Task<WebResponseContent> CreatePage(Bible_Sponsor_Topic news);
    }
 }
