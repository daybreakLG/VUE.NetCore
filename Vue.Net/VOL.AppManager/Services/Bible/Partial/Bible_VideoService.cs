/*
 *所有关于Bible_Video类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Bible_VideoService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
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

namespace VOL.AppManager.Services
{
    public partial class Bible_VideoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBible_VideoRepository _repository;//访问数据库

        [ActivatorUtilitiesConstructor]
        public Bible_VideoService(
            IBible_VideoRepository dbRepository,
            IHttpContextAccessor httpContextAccessor
            )
        : base(dbRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = dbRepository;
            //多租户会用到这init代码，其他情况可以不用
            //base.Init(dbRepository);
        }


        protected override void Init(IRepository<Bible_Video> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            //IsMultiTenancy = true;
            LimitUpFileSizee = 100;
        }

        /// <summary>
        /// 设置固定排序方式及显示用户过滤
        /// </summary>
        /// <param name="pageData"></param>
        /// <returns></returns>
        public override PageGridData<Bible_Video> GetPageData(PageDataOptions pageData)
        {
            int classificationId = -1;
            //树形菜单传查询角色下所有用户
            if (pageData.Value != null)
            {
                classificationId = pageData.Value.ToString().GetInt();
            }
            QueryRelativeExpression = (IQueryable<Bible_Video> queryable) =>
            {
                //查看 
                return queryable.Where(x => classificationId == x.ClassificationId);
            };
            base.OrderByExpression = x => new Dictionary<object, Core.Enums.QueryOrderBy>() {
                { x.CreateDate, Core.Enums.QueryOrderBy.Desc },
                { x.Enable,Core.Enums.QueryOrderBy.Desc}
            };
            return base.GetPageData(pageData);
        }

        public override WebResponseContent Upload(List<IFormFile> files)
        {
            LimitUpFileSizee = 500;
            return base.Upload(files);
        }
    }
}
