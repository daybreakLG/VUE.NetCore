/*
*所有关于Game_Purchase类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Game_PurchaseService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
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
using System.Collections.Generic;
using System;

namespace VOL.AppManager.Services
{
    public partial class Game_PurchaseService
    {
        protected override void Init(IRepository<Game_Purchase> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            //IsMultiTenancy = true;
            //如果该属性存在,则表示需要切换数据库
            base.Init(repository);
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
                //int launchId = (int)(userModel?.MainData?["LaunchId"].ToInt());

                //int purchasesNumber = (int)(userModel?.MainData?["PurchasesNumber"].ToInt());

                //int createId = (int)(userModel?.MainData?["CreateID"].ToInt());

                //var launch = Game_LaunchRepository.Instance.FindAsIQueryable(x => x.LaunchId == launchId).FirstOrDefault();

                //var currency = purchasesNumber * launch.UnitPrice;

                //var UserCurrency = Game_CurrencyRepository.Instance.FindAsIQueryable(x => x.UserId == createId).FirstOrDefault();
                //if (UserCurrency != null)
                //{
                //    UserCurrency.Wallet -= currency;
                //    Game_CurrencyRepository.Instance.Update(UserCurrency, true);
                //}
                //else
                //{
                //    return WebResponseContent.Instance.Error("账户余额不够,请充值！");
                //}

                //Game_Currency_RecordRepository.Instance.Add(new Game_Currency_Record { Type = 3, Enable = 1, CurrencyId = -(int)purchase.PurchaseId }, true);

                return responseData.OK();
            };
            AddOnExecuted = (Game_Purchase purchase, object obj) =>
            {
                var launch = Game_LaunchRepository.Instance.FindAsIQueryable(x => x.LaunchId == purchase.LaunchId).FirstOrDefault();

                //新增的明细
                List<Game_Purchase_Settings> add = obj as List<Game_Purchase_Settings>;
                //评价预测值
                var average = (add.Sum(s => s.Forecast)) / (add.Count);

                purchase.ForecastAverage = (decimal)average;

                var launchTotCount = Game_PurchaseRepository.Instance.FindAsIQueryable(x => x.LaunchId == purchase.LaunchId).Sum(s => s.PurchasesNumber);

                if (launchTotCount > launch.UnitsNumber)
                {
                    return WebResponseContent.Instance.Error("剩余单元总数不够，联系管理员补充单元数！");
                }

                // 数量 * 单价
                var currency = purchase.PurchasesNumber * launch.UnitPrice;

                var UserCurrency = Game_CurrencyRepository.Instance.FindAsIQueryable(x => x.UserId == purchase.CreateID).FirstOrDefault();
                if (UserCurrency != null)
                {
                    UserCurrency.Wallet -= currency;
                    Game_CurrencyRepository.Instance.Update(UserCurrency, true);
                }
                else
                {
                    return WebResponseContent.Instance.Error("账户余额不够,请充值！");
                }

                Game_Currency_RecordRepository.Instance.Add(new Game_Currency_Record
                {
                    Type = 3,
                    Enable = 1,
                    AuditStatus = 1,
                    AuditDate = DateTime.Now,
                    CurrencyId = (int)launch.LaunchId,
                    Currency = -currency,
                    CreateDate = purchase.CreateDate,
                    CreateID = purchase.CreateID,
                    Creator = purchase.Creator,
                    Description = "消费购买"
                }, true);

                //var d =  1/0;
                //更新游戏总金额
                launch.TotalPrice += currency;
                // launch.UnitsNumber -= purchase.PurchasesNumber;

                Game_LaunchRepository.Instance.Update(launch, true);

                //在此操作tableExtra从表信息
                return WebResponseContent.Instance.OK();

            };
            return base.Add(saveDataModel);
        }

    }
}
