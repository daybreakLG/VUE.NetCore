/*
 *所有关于Game_Launch类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Game_LaunchService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
*/
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;
using System.Linq;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using VOL.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using VOL.AppManager.Repositories;
using System;
using System.Collections.Generic;

namespace VOL.AppManager.Services
{
    public partial class Game_LaunchService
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
            int total = Game_LaunchRepository.Instance.FindAsIQueryable(x => 1 == 1).Count();

            var date = DateTime.Now.ToString("yyyyMMdd");

            string str = total.ToString().PadLeft(4, '0');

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
                userModel.MainData["No"] = this.GetMadeNo("");

                //DateTime StartDate = (DateTime)(userModel?.MainData?["StartDate"].ToDateTime());

                //var detailData = new List<Dictionary<string, object>>();

                //var dictionaryList = new Dictionary<string, object>();

                ////DateTime someDay = new DateTime(); //此处换成你bai实际的日期
                //int wd = (int)StartDate.DayOfWeek;
                //for (int i = 0; i < 7; i++)
                //{
                //    dictionaryList = new Dictionary<string, object>();
                //    DateTime currentDay = StartDate.AddDays(i);
                //    dictionaryList.Add("Day", currentDay);
                //    dictionaryList.Add("Forecast", 0);
                //    dictionaryList.Add("Enable", 1);
                //    detailData.Add(dictionar yList);
                //}
                //saveDataModel.DetailData = detailData;

                return responseData.OK();
            };
            AddOnExecuted = (Game_Launch gamelaunch, object obj) =>
            {
                //在此操作tableExtra从表信息
                return WebResponseContent.Instance.OK();

            };

            return base.Add(saveDataModel);
        }

        private int DateDiff(DateTime dateStart, DateTime dateEnd)
        {
            DateTime start = Convert.ToDateTime(dateStart.ToShortDateString());
            DateTime end = Convert.ToDateTime(dateStart.ToShortDateString());

            TimeSpan sp = end.Subtract(start);

            return sp.Days;
        }
    }
}
