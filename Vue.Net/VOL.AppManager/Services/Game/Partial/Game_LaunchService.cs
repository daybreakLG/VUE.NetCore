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
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using VOL.Core.ManageUser;

namespace VOL.AppManager.Services
{
    public partial class Game_LaunchService
    {
        protected override void Init(IRepository<Game_Launch> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            //IsMultiTenancy = true;
            //如果该属性存在,则表示需要切换数据库
            base.Init(repository);
        }

        /// <summary>
        /// 生成 编号
        /// </summary>
        /// <param name="type">合同类别</param>
        /// <returns></returns>
        public string GetMadeNo(string type)
        {
            string value = type;
            //获取查询到的总和数
            int total = Game_LaunchRepository.Instance.FindAsIQueryable(x => 1 == 1).Count();
            total++;
            var date = DateTime.Now.ToString("yyyyMMdd");

            string str = total.ToString().PadLeft(4, '0');

            return value + date + str;

        }
        public override PageGridData<Game_Launch> GetPageData(PageDataOptions options)
        {
            return base.GetPageData(options);
        }

        public override object GetDetailPage(PageDataOptions pageData)
        {
            return base.GetDetailPage(pageData);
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

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        public override WebResponseContent Update(SaveModel saveModel)
        {
            //此处saveModel是从前台提交的原生数据，可对数据进修改过滤
            UpdateOnExecute = (SaveModel model) =>
            {
                //如果返回false,后面代码不会再执行
                return new WebResponseContent().OK();
            };
            //编辑方法保存数据库前处理
            //UpdateOnExecuting = (Game_Launch order, object addList, object updateList, List<object> delKeys) =>
            //{
            //    if (order.TranNo == "2019000001810001")
            //    {
            //        return new WebResponseContent().Error("不能更新此[" + order.TranNo + "]单号");
            //    }
            //    //新增的明细
            //    List<SellOrderList> add = addList as List<SellOrderList>;
            //    //修改的明细
            //    List<SellOrderList> update = updateList as List<SellOrderList>;
            //    //删除的行的Id
            //    var guids = delKeys?.Select(x => (Guid)x);
            //    return new WebResponseContent().OK();
            //};

            //编辑方法保存数据库后处理
            //此方法中已开启了事务，如果在此方法中做其他数据库操作，请不要再开启事务
            // 在保存数据库后的操作，此时已进行数据提交，但未提交事务，如果返回false，则会回滚提交
            UpdateOnExecuted = (Game_Launch order, object addList, object updateList, List<object> delKeys) =>
            {
                //新增的明细
                List<Game_Launch_Settings> add = addList as List<Game_Launch_Settings>;

                //修改的明细
                List<Game_Launch_Settings> update = updateList as List<Game_Launch_Settings>;
                var average = (add.Sum(s => s.Forecast) + update.Sum(s => s.Forecast)) / (add.Count + update.Count);
                //删除的行的主键
                var guids = delKeys?.Select(x => (Guid)x);

                order.ForecastAverage = (decimal)average;
                Game_LaunchRepository.Instance.Update(order, x => new { x.ForecastAverage }, true);

                return new WebResponseContent().OK();
            };

            return base.Update(saveModel);
        }

        private int DateDiff(DateTime dateStart, DateTime dateEnd)
        {
            DateTime start = Convert.ToDateTime(dateStart.ToShortDateString());
            DateTime end = Convert.ToDateTime(dateStart.ToShortDateString());

            TimeSpan sp = end.Subtract(start);

            return sp.Days;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> Settlement(int id)
        {
            UserInfo userInfo = UserContext.Current.UserInfo;
            return await Task.Run(() =>
            {
                WebResponseContent webResponse = repository.DbContextBeginTransaction(() =>
                {
                    var game_Launch = Game_LaunchRepository.Instance.FindAsIQueryable(x => x.LaunchId == id).FirstOrDefault();

                    var userPurchase = Game_PurchaseRepository.Instance.FindAsIQueryable(x => x.LaunchId == game_Launch.LaunchId);

                    var nongmingshouyi = game_Launch.TotalPrice * Proportion(4);

                    //农名收益
                    var userCurrency = Game_CurrencyRepository.Instance.FindAsIQueryable(x => x.UserId == game_Launch.CreateID).FirstOrDefault();

                    if (userCurrency == null)
                    {
                        Game_CurrencyRepository.Instance.Add(new Game_Currency { UserId = game_Launch.CreateID, Wallet = nongmingshouyi });
                    }
                    else
                    {
                        Game_CurrencyRepository.Instance.Update(new Game_Currency
                        {
                            UserId = game_Launch.CreateID,
                            CurrencyId = userCurrency.CurrencyId,
                            Wallet = userCurrency.Wallet + nongmingshouyi
                        }, true);
                    }

                    Game_Currency_RecordRepository.Instance.Add(new Game_Currency_Record()
                    {
                        AuditStatus = 1,
                        AuditDate = DateTime.Now,
                        AuditID = userInfo.User_Id,
                        Auditor = userInfo.UserName,
                        CreateID = game_Launch.CreateID,
                        CreateDate = DateTime.Now,
                        Enable = 1,
                        CurrencyId = (int)game_Launch.LaunchId,
                        Description = "农民受益",
                        Type = 3,
                        Currency = nongmingshouyi
                    });
                    //平台抽成
                    var pingtai = Game_CurrencyRepository.Instance.FindAsIQueryable(x => x.UserId == 1).FirstOrDefault();
                    var pingtaichoucheng = game_Launch.TotalPrice * Proportion(4);
                    if (pingtai == null)
                    {
                        Game_CurrencyRepository.Instance.Add(new Game_Currency { UserId = 1, Wallet = nongmingshouyi });
                    }
                    else
                    {
                        Game_CurrencyRepository.Instance.Update(new Game_Currency
                        {
                            UserId = pingtai.UserId,
                            CurrencyId = pingtai.CurrencyId,
                            Wallet = pingtai.Wallet + nongmingshouyi,
                        }, true);
                    }

                    Game_Currency_RecordRepository.Instance.Add(new Game_Currency_Record()
                    {
                        AuditStatus = 1,
                        AuditDate = DateTime.Now,
                        AuditID = userInfo.User_Id,
                        Auditor = userInfo.UserName,
                        CreateID = 1,
                        Enable = 1,
                        CreateDate = DateTime.Now,
                        CurrencyId = (int)game_Launch.LaunchId,
                        Description = "平台抽成",
                        Currency = pingtaichoucheng,
                        Type = 3,
                    }); ;

                    var totalPrice = game_Launch.TotalPrice - pingtaichoucheng - nongmingshouyi;

                    #region

                    #endregion

                    #region  计算排名
                    var result = (from x in userPurchase.AsParallel() select new { Key = x, Value = Math.Abs(x.ForecastAverage - game_Launch.ForecastAverage) })
                                 .OrderBy(x => x.Value).Take(3); // 太多了，按照接近程度 take 3 个。

                    //前三名总购买数
                    decimal totalPurchasesNumber = result.Sum(s => s.Key.PurchasesNumber);

                    var rankingList = new List<Game_Purchase>();
                    int ranking = 1;
                    result.ToList().ForEach(x =>
                    {
                        x.Key.Ranking = ranking;
                        x.Key.SumOfMoney = (totalPrice * Proportion(x.Key.Ranking));//totalPurchasesNumber *

                        x.Key.ModifyDate = DateTime.Now;
                        x.Key.ModifyID = userInfo.User_Id;
                        x.Key.Modifier = userInfo.UserName;
                        x.Key.AuditStatus = x.Key.AuditStatus;
                        x.Key.AuditDate = x.Key.AuditDate;
                        x.Key.Auditor = x.Key.Auditor;
                        x.Key.AuditID = x.Key.AuditID;


                        ranking++;
                        rankingList.Add(x.Key);
                    });
                    //结算没有排名的人员
                    var ids = result.ToList().Select(s => s.Key.CreateID);
                    userPurchase.Where(w => !ids.Contains(w.CreateID)).ToList().ForEach(x =>
                    {
                        x.Enable = 1;//结束
                        x.AuditStatus = x.AuditStatus;
                        x.AuditDate = x.AuditDate;
                        x.Auditor = x.Auditor;
                        x.AuditID = x.AuditID;
                        x.ModifyDate = DateTime.Now;
                        x.ModifyID = userInfo.User_Id;
                        x.Modifier = userInfo.UserName;
                        rankingList.Add(x);
                    });


                    Game_PurchaseRepository.Instance.UpdateRange(rankingList, true);

                    game_Launch.TotalPrice = totalPrice;//更新总资金池
                    game_Launch.SumOfMoney = nongmingshouyi;//更新农民收益
                    game_Launch.IsSettlement = 1; //更新结算状态
                    game_Launch.Enable = 1;
                    Game_LaunchRepository.Instance.Update(game_Launch, true);

                    //Game_Purchase_SettingsRepository.Instance.ExecuteSqlCommand("update  Game_Purchase_Settings set ");
                    #endregion

                    return new WebResponseContent().OK("结算成功!");

                });
                //判断事务是否执行成功
                if (webResponse.Status)
                {
                    webResponse.Message = "结算成功！";
                    webResponse.OK();
                    return webResponse;
                    //return WebResponseContent.Instance.OK();
                    // return new WebResponseContent().OK();
                }
                else
                {
                    webResponse.Message = "结算失败！";
                    webResponse.Error();
                    return webResponse;
                    //return WebResponseContent.Instance.Error();
                    //return new WebResponseContent().Error();
                }
            });

        }

        private decimal Proportion(int type)
        {
            decimal roportion = 0;
            switch (type)
            {
                case 1:
                    roportion = (decimal)0.60; break;
                case 2:
                    roportion = (decimal)0.30; break;
                case 3:
                    roportion = (decimal)0.10; break;
                case 4:
                    roportion = (decimal)0.10; break;
                case 5:
                    roportion = (decimal)0.10; break;
            }
            return roportion;
        }

        public decimal Main(decimal[] array, decimal near)
        {
            var result = (from x in array.AsParallel() select new { Key = x, Value = Math.Abs(x - near) })
                          .OrderBy(x => x.Value).Take(3); // 太多了，按照接近程度 take 10 个。
            result.ToList().ForEach(x => Console.Write(x.Key + " "));
            Console.Write("\r\n **************");
            return near;
        }

        public decimal binarysearchKey(decimal[] array, decimal targetNum)
        {
            Array.Sort(array);
            for (int i = 0; i < array.Length; i++)
            {

                // System.out.println(array[i]);
            }
            //int targetindex = 0;
            int left = 0, right = 0;
            for (right = array.Length - 1; left != right;)
            {
                int midIndex = (right + left) / 2;
                decimal mid = (right - left);
                decimal midValue = array[midIndex];
                if (targetNum == midValue)
                {
                    return midIndex;
                }
                if (targetNum > midValue)
                {
                    left = midIndex;
                }
                else
                {
                    right = midIndex;
                }

                if (mid <= 1)
                {
                    break;
                }
            }
            decimal rightnum = array[right];
            decimal leftnum = array[left];
            decimal ret = Math.Abs((rightnum - leftnum) / 2) > Math.Abs(rightnum - targetNum) ? rightnum : leftnum;

            //LoggerFactory.Create
            // System.out.println("和要查找的数：" + targetNum + "最接近的数：" + ret);
            return ret;
        }

        public decimal threeSumClosest(decimal[] arr, decimal t)
        {
            Array.Sort(arr);
            decimal closeNum = arr[0] + arr[1] + arr[2];
            for (int i = 0; i <= arr.Length; i++)
            {
                int j = i + 1;
                int k = arr.Length - 1;
                while (j < k)
                {
                    decimal tmp = arr[i] + arr[j] + arr[k];
                    if (Math.Abs(tmp - t) < Math.Abs(closeNum - t))
                    {
                        closeNum = tmp;
                    }
                    if (tmp < t)
                    {
                        j++;
                    }
                    else if (tmp > t)
                    {
                        k--;
                    }
                    else
                    {
                        return tmp;
                    }
                }
            }
            return closeNum;
        }

    }
}
