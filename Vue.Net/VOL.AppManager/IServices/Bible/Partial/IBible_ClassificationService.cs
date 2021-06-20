/*
*所有关于Bible_Classification类的业务代码接口应在此处编写
*/
using System.Threading.Tasks;

using VOL.Core.Utilities;

namespace VOL.AppManager.IServices
{
    public partial interface IBible_ClassificationService
    {

        Task<WebResponseContent> GetChildTopic(int type);


    }
 }
