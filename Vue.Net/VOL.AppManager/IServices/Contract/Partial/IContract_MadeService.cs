/*
*所有关于Contract_Made类的业务代码接口应在此处编写
*/
using VOL.Core.BaseProvider;
using VOL.Entity.DomainModels;
using VOL.Core.Utilities;
using System.Linq.Expressions;
namespace VOL.AppManager.IServices
{
    public partial interface IContract_MadeService
    {
        string GetMadeNo(string type);

        PageGridData<Contract_Made> GetData(PageDataOptions options);


        PageGridData<Contract_Made> Get(PageDataOptions CreateID);
    }
 }
