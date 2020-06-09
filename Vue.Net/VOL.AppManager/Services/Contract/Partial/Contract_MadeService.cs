/*
 *所有关于Contract_Made类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Contract_MadeService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
*/
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;
using System.Linq;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using VOL.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using VOL.AppManager.Repositories;
using System;
using VOL.Core.Infrastructure;

namespace VOL.AppManager.Services
{
    public partial class Contract_MadeService
    {
        /// <summary>
        /// 生成合同编号
        /// </summary>
        /// <param name="type">合同类别</param>
        /// <returns></returns>
        public string GetMadeNo(string type)
        {
            string value = type;
            //获取查询到的总和数
            int total = Contract_MadeRepository.Instance.FindAsIQueryable(x => 1 == 1).Count();

            var no_rule = Contract_TemplateRepository.Instance.FindAsIQueryable(x => x.Type == type).FirstOrDefault();

            var date = DateTime.Now.ToString("yyyyMMdd");

            string str = total.ToString().PadLeft(no_rule != null ? no_rule.No : 1, '0');

            return value + date + str;

        }

        /// <summary>
        /// 自定义保存从表数据逻辑
        /// </summary>
        /// <param name="saveDataModel"></param>
        /// <returns></returns>
        public override WebResponseContent Add(SaveModel saveDataModel)
        {
            WebResponseContent responseData = new WebResponseContent();
            base.AddOnExecute = (SaveModel userModel) =>
            {
                string type = userModel?.MainData?["Type"].ToString();

                userModel.MainData["MadeNo"] = this.GetMadeNo(type);

                return responseData.OK();
            }; 
            return base.Add(saveDataModel);
        }

        /// <summary>
        /// 修改用户拦截过滤
        /// 
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        //public override WebResponseContent Update(SaveModel saveModel)
        //{ 
        //    return base.Update(saveModel);
        //}
    }
}
