/*
 *所有关于Game_Purchase_Settings类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Game_Purchase_SettingsService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
*/
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;
using System.Linq;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using VOL.Core.Extensions;
using Microsoft.EntityFrameworkCore;

namespace VOL.AppManager.Services
{
    public partial class Game_Purchase_SettingsService
    {

        public override WebResponseContent Add(SaveModel saveDataModel)
        {
            WebResponseContent responseData = new WebResponseContent();
            //base.AddOnExecute = (SaveModel userModel) =>
            //{
            //    userModel.MainData["No"] = this.GetMadeNo("");

            //    DateTime StartDate = (DateTime)(userModel?.MainData?["StartDate"].ToDateTime());

            //    DateTime EndDate = (DateTime)(userModel?.MainData?["EndDate"].ToDateTime());
            //    var days = DateDiff(StartDate, EndDate);

            //    var detailData = new List<Dictionary<string, object>>();

            //    for (int i = 0; i < days; i++)
            //    {

            //    }
            //    detailData.AddRange(new Dictionary<string, object>());

            //    // var userModel.MainData["StartDate"] = this.GetMadeNo("");

            //    //  userModel.MainData["StartDate"] = this.GetMadeNo("");

            //    return responseData.OK();
            //};

            return base.Add(saveDataModel);
        }
    }
}
