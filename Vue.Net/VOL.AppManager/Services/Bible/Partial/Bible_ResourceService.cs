/*
 *所有关于Bible_Resource类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Bible_ResourceService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
*/
using VOL.Core.BaseProvider;
using VOL.Core.Extensions.AutofacManager;
using VOL.Entity.DomainModels;
using System.Linq;
using VOL.Core.Utilities;
using System.Linq.Expressions;
using VOL.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using VOL.AppManager.IRepositories;
using System.Collections.Generic;
using VOL.Core.Enums;
using VOL.AppManager.Repositories;
using VOL.Entity;

namespace VOL.AppManager.Services
{
    public partial class Bible_ResourceService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBible_ResourceRepository _repository;//访问数据库

        [ActivatorUtilitiesConstructor]
        public Bible_ResourceService(IBible_ResourceRepository dbRepository, IHttpContextAccessor httpContextAccessor)
        : base(dbRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = dbRepository;
            //多租户会用到这init代码，其他情况可以不用
            //base.Init(dbRepository);
        }

        //public override PageGridData<Bible_Resource> GetPageData(PageDataOptions options)
        //{
        //    //查询前可以自已设定查询表达式的条件
        //    QueryRelativeExpression = (IQueryable<Bible_Resource> queryable) =>
        //    {
        //        return queryable;
        //    };

        //    //此处是从前台提交的原生的查询条件，这里可以自己过滤
        //    QueryRelativeList = (List<SearchParameters> parameters) =>
        //    {
        //        if (parameters.Where(s => s.Name == "ResourseType").Any())
        //        {

        //        }
        //    };

        //    //QueryRelativeList.Equal<>
        //    //指定多个字段进行排序
        //    //OrderByExpression = x => new Dictionary<object, QueryOrderBy>() {
        //    //    { x.CreateDate,QueryOrderBy.Desc },
        //    //    { x.Enable,QueryOrderBy.Desc}
        //    //};

        //    //查询完成后，在返回页面前可对查询的数据进行操作
        //    //GetPageDataOnExecuted = (PageGridData<Bible_Resource> grid) =>
        //    //{
        //    //    //可对查询的结果的数据操作
        //    //    List<Bible_Resource> sellOrders = grid.rows;
        //    //};

        //    return base.GetPageData(options);
        //}

        public override PageGridData<Bible_Resource> GetPageData(PageDataOptions options)
        {
            //查询前可以自已设定查询表达式的条件
            QueryRelativeExpression = (IQueryable<Bible_Resource> queryable) =>
            {
                return queryable;
            };

            //此处是从前台提交的原生的查询条件，这里可以自己过滤
            QueryRelativeList = (List<SearchParameters> parameters) =>
            {

            };
            //指定多个字段进行排序
            OrderByExpression = x => new Dictionary<object, QueryOrderBy>() {
                { x.CreateDate,QueryOrderBy.Desc },
                { x.Enable,QueryOrderBy.Desc}
            };
     
            //查询完成后，在返回页面前可对查询的数据进行操作
            GetPageDataOnExecuted = (PageGridData<Bible_Resource> grid) =>
            {
                //可对查询的结果的数据操作
                List<Bible_Resource> resources = grid.rows;
                var ids = resources.Select(s => s.RelationId).Distinct();
                var titles = Enumerable.Empty<Snapshot>();
                if (options.Value.ToInt() == 5)
                {
                    //var voids = Bible_VideoRepository.Instance.FindAsIQueryable()
                    titles = Bible_VideoRepository.Instance.FindAsIQueryable(x => ids.Contains(x.VideoId)).Select(s => new Snapshot { Id = s.VideoId, Name = s.Title }).ToList();
                }

                if (options.Value.ToInt() == 4)
                {
                    if (ids.Count() > 0)
                    {
                        //查询任务关联视频的Name
                        var sql = $"select t1.TaskId as 'Id',t2.Title 'Name' from  bible_video_task t1  LEFT JOIN bible_video t2 on t1.VideoId = t2.VideoId where 1=1 and  t1.TaskId in(" + string.Join(",", ids) + ")";

                        titles = Bible_Video_TaskRepository.Instance.DapperContext.QueryList<Snapshot>(sql, null);

                    }
                }

                resources.ForEach(s =>
                    {
                        if (s.RelationId == 1 && s.ResourseType == 6)
                        {
                            s.Title = "会员直播";
                        }
                        if (s.RelationId == 2 && s.ResourseType == 6)
                        {
                            s.Title = "普通用户直播";
                        }

                        s.Title = titles.Where(w => w.Id == s.RelationId).FirstOrDefault()?.Name;
                    });

            };

            return base.GetPageData(options);
        }

    }
}
