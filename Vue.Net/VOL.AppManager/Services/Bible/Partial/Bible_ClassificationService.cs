/*
 *所有关于Bible_Classification类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Bible_ClassificationService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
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
using System.Threading.Tasks;
using VOL.AppManager.Repositories;
using VOL.Core.UserManager;
using VOL.Entity.SystemModels;
using System.Collections.Generic;
using VOL.Core.Configuration;
using VOL.Core.Enums;

namespace VOL.AppManager.Services
{
    public partial class Bible_ClassificationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBible_ClassificationRepository _repository;//访问数据库

        [ActivatorUtilitiesConstructor]
        public Bible_ClassificationService(
            IBible_ClassificationRepository dbRepository,
            IHttpContextAccessor httpContextAccessor
            )
        : base(dbRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = dbRepository;
            //多租户会用到这init代码，其他情况可以不用
            //base.Init(dbRepository);
        }

        protected override void Init(IRepository<Bible_Classification> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            //IsMultiTenancy = true;
            LimitUpFileSizee = 100;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> GetChildTopic(int type)
        {
           // int roleId = UserContext.Current.RoleId;
            var data = new List<TreeNode>();// RoleContext.GetAllChildren(UserContext.Current.RoleId);
            //不是超级管理，将自己的角色查出来，在树形菜单上作为根节点
            var self =  _repository.FindAsIQueryable(x => x.Type == type)
                 .Select(s => new TreeNode()
                 {
                     Id = s.ClassificationId,
                     ParentId = s.ParentId.Value,//将自己的角色作为root节点
                     Name = s.Name
                 }).ToList();
            data.AddRange((IEnumerable<TreeNode>)self);
            return WebResponseContent.Instance.OK(null, data);
        }

        //public override PageGridData<Bible_Classification> GetPageData(PageDataOptions options)
        //{
        //    if (options.Value.GetInt() == 1)
        //    {

        //    }
        //    //查询前可以自已设定查询表达式的条件
        //    QueryRelativeExpression = (IQueryable<Bible_Classification> queryable) =>
        //    {
        //        return queryable.Where(x => x.ParentId == 0);
        //    };

        //    //此处是从前台提交的原生的查询条件，这里可以自己过滤
        //    QueryRelativeList = (List<SearchParameters> parameters) =>
        //    {

        //    };
        //    //指定多个字段进行排序
        //    OrderByExpression = x => new Dictionary<object, QueryOrderBy>() {
        //        { x.CreateDate,QueryOrderBy.Desc },
        //        { x.Enable,QueryOrderBy.Desc}
        //    };

        //    //查询完成后，在返回页面前可对查询的数据进行操作
        //    GetPageDataOnExecuted = (PageGridData<Bible_Classification> grid) =>
        //    {
        //        //可对查询的结果的数据操作
        //        List<Bible_Classification> sellOrders = grid.rows;
        //    };

        //   // var rows = await query.TakeOrderByPage(options.Page, options.Rows)
        //   //.OrderBy(x => x.ClassificationId).Select(s => new
        //   //{
        //   //    s.ClassificationId,
        //   //    s.ParentId,
        //   //    s.Name,
        //   //    s.ClassificationType,
        //   //    s.IsRecommend,
        //   //    s.Url,
        //   //    s.Type,
        //   //    s.Enable,
        //   //    s.CreateDate,
        //   //    s.Creator,
        //   //    s.Modifier,
        //   //    s.ModifyDate,
        //   //    s.OrderNo,
        //   //    hasChildren = true
        //   //}).ToListAsync();
        //   // return JsonNormal(new { total = await query.CountAsync(), rows });

        //    return base.GetPageData(options);
        //}
        
    }
}
