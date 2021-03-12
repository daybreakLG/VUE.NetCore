/*
 *所有关于Game_Currency_Record类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Game_Currency_RecordService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
*/
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;
using System.Linq;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using VOL.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using VOL.AppManager.Repositories;

namespace VOL.AppManager.Services
{
    public partial class Game_Currency_RecordService
    {
        protected override void Init(IRepository<Game_Currency_Record> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            //IsMultiTenancy = true;
            //如果该属性存在,则表示需要切换数据库
            base.Init(repository);
        }
        public override WebResponseContent Audit(object[] keys, int? auditStatus, string auditReason)
        {
            //审核保存前处理
            AuditOnExecuting = (List<Game_Currency_Record> record) =>
            {
                return new WebResponseContent().OK();
            };

            AuditOnExecuted = (List<Game_Currency_Record> record) =>
            {
                var ids = record.Select(s => s.RecordId);
                var usersRecords = Game_Currency_RecordRepository.Instance.FindAsIQueryable(x => ids.Contains(x.RecordId)).Select(s => new { s.CreateID, s.Currency }).ToList();
                var userCurrency = Game_CurrencyRepository.Instance.FindAsIQueryable(x => usersRecords.Select(s => s.CreateID).Contains(x.UserId));

                var inserts = new List<Game_Currency>();
                var updates = new List<Game_Currency>();
                usersRecords.ForEach(s =>
                {
                    //userCurrency.ForEachAsync(f =>
                    //{
                    //    if (f.UserId == s.CreateID)
                    //    {
                    //        Game_CurrencyRepository.Instance.Add(new Game_Currency { UserId = s.CreateID, Wallet = s.Currency }, true);
                    //    }
                    //    else
                    //    {
                    //        f.Wallet += s.Currency;
                    //        Game_CurrencyRepository.Instance.Update(s, true);
                    //    }
                    //});

                    var currency = userCurrency.Where(w => w.UserId == s.CreateID);
                    if (!currency.Any())
                    {
                        Game_CurrencyRepository.Instance.Add(new Game_Currency { UserId = s.CreateID, Wallet = s.Currency }, true);
                    }
                    else
                    {
                        //currency.FirstOrDefault().Wallet = currency.FirstOrDefault().Wallet + s.Currency;
                        updates.Add(new Game_Currency
                        {
                            UserId = s.CreateID,
                            CurrencyId = currency.FirstOrDefault().CurrencyId,
                            Wallet = currency.FirstOrDefault().Wallet + s.Currency
                        });
                    }
                });

                if (updates.Count > 0)
                {
                    Game_CurrencyRepository.Instance.UpdateRange(updates, true);
                }

                return new WebResponseContent().OK();
            };
            return base.Audit(keys, auditStatus, auditReason);
        }


    }
}
