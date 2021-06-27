/*
 *接口编写处...
*如果接口需要做Action的权限验证，请在Action上使用属性
*如: [ApiActionPermission("Bible_Classification",Enums.ActionPermissionOptions.Search)]
 */
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

using VOL.AppManager.IServices;
using VOL.AppManager.Repositories;
using VOL.Core.Const;
using VOL.Core.Enums;
using VOL.Core.Extensions;
using VOL.Core.Filters;
using VOL.Entity.DomainModels;

namespace VOL.AppManager.Controllers
{
    public partial class Bible_ClassificationController
    {
        private readonly IBible_ClassificationService _service;//访问业务代码
        private readonly IHttpContextAccessor _httpContextAccessor;

        [ActivatorUtilitiesConstructor]
        public Bible_ClassificationController(
            IBible_ClassificationService service,
            IHttpContextAccessor httpContextAccessor
        )
        : base(service)
        {
            _service = service;
            _httpContextAccessor = httpContextAccessor;
        }

        //

        /// <summary>
        /// 获取当前角色下的所有角色 
        /// </summary>
        /// <returns></returns>
        //[HttpPost, Route("getChildTopic")]
        //[ApiActionPermission(ActionPermissionOptions.Search)]
        //public IActionResult GetUserChildRoles()
        //{
        //    int roleId = UserContext.Current.RoleId;
        //    var data = RoleContext.GetAllChildren(UserContext.Current.RoleId);

        //    //if (UserContext.Current.IsSuperAdmin)
        //    //{
        //    //    return Json(WebResponseContent.Instance.OK(null, data));
        //    //}
        //    //不是超级管理，将自己的角色查出来，在树形菜单上作为根节点
        //    var self = IBible_ClassificationRepository.Instance.FindAsIQueryable(x => x.Role_Id == roleId)
        //         .Select(s => new VOL.Core.UserManager.RoleNodes()
        //         {
        //             Id = s.Role_Id,
        //             ParentId = 0,//将自己的角色作为root节点
        //             RoleName = s.RoleName
        //         }).ToList();
        //    data.AddRange(self);
        //    return Json(WebResponseContent.Instance.OK(null, data));
        //}
        [HttpGet, Route("getChildTopic")]
        [ApiActionPermission(ActionPermissionOptions.Search)]
        public async Task<IActionResult> GetChildTopic(int type)
        {
            return Json(await Service.GetChildTopic(type));
        }


        /// <summary>
        /// treetable 获取子节点数据(2021.05.02)
        /// </summary>
        /// <param name="loadData"></param>
        /// <returns></returns>
        [ApiActionPermission(ActionPermissionOptions.Search)]
        [HttpPost, Route("GetPageData")]
        public override ActionResult GetPageData([FromBody] PageDataOptions loadData)
        {
            //获取根节点数据(对应Sys_Role1.js中searchBefore方法)
            if (loadData.Value.GetInt() == 1)
            {
                return GetTreeTableRootData(loadData).Result;
            }
            return base.GetPageData(loadData);
        }

        /// <summary>
        /// treetable 获取子节点数据(2021.05.02)
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("getTreeTableRootData")]
        [ApiActionPermission(ActionPermissionOptions.Search)]
        public async Task<ActionResult> GetTreeTableRootData([FromBody] PageDataOptions options)
        {
            List<SearchParameters> searchParametersList = new List<SearchParameters>();
            if (!string.IsNullOrEmpty(options.Wheres))
            {
                try
                {
                    searchParametersList = options.Wheres.DeserializeObject<List<SearchParameters>>();
                }
                catch { }
            }
            int itemtype = 0;
            foreach (var item in searchParametersList)
            {
                if (item.Name == "Type")
                {
                    if (!string.IsNullOrEmpty(item.Value))
                    {
                        itemtype = (int)item.Value.ToInt32();
                    }
                }
            }
            //  options = ValidatePageOptions(options, out IQueryable<Bible_Classification> queryable);
            //获取排序字段
            //  Dictionary<object, QueryOrderBy> orderbyDic = GetPageDataSort(options, TProperties);

            //页面加载根节点数据条件x => x.ParentId == 0,自己根据需要设置
            var query = Bible_ClassificationRepository.Instance.FindAsIQueryable(x => x.ParentId == 0 && x.Type == itemtype);
            var rows = await query.TakeOrderByPage(options.Page, options.Rows)
                .OrderBy(x => x.ClassificationId).Select(s => new
                {
                    s.ClassificationId,
                    s.ParentId,
                    s.Name,
                    s.ClassificationType,
                    s.IsRecommend,
                    s.Url,
                    s.Type,
                    s.Enable,
                    s.CreateDate,
                    s.Creator,
                    s.Modifier,
                    s.ModifyDate,
                    s.OrderNo,
                    s.Level,
                    hasChildren = true
                }).ToListAsync();
            return JsonNormal(new { total = await query.CountAsync(), rows });
        }
        /// <summary>
        /// 验证排序与查询字段合法性
        /// </summary>
        /// <param name="options"></param>
        /// <param name="queryable"></param>
        /// <returns></returns>
        //private PageDataOptions ValidatePageOptions(PageDataOptions options, out IQueryable<T> queryable)
        //{
        //    options = options ?? new PageDataOptions();

        //    List<SearchParameters> searchParametersList = new List<SearchParameters>();
        //    if (!string.IsNullOrEmpty(options.Wheres))
        //    {
        //        try
        //        {
        //            searchParametersList = options.Wheres.DeserializeObject<List<SearchParameters>>();
        //        }
        //        catch { }
        //    }
        //             //  Connection
        //    // queryable = repository.DbContext.Set<T>();
        //    //2020.08.15添加自定义原生查询sql或多租户
        //   // queryable = GetSearchQueryable();

        //    //判断列的数据类型数字，日期的需要判断值的格式是否正确
        //    for (int i = 0; i < searchParametersList.Count; i++)
        //    {
        //        SearchParameters x = searchParametersList[i];
        //        x.DisplayType = x.DisplayType.GetDBCondition();
        //        if (string.IsNullOrEmpty(x.Value))
        //        {
        //            continue;
        //        }
        //        PropertyInfo property = TProperties.Where(c => c.Name.ToUpper() == x.Name.ToUpper()).FirstOrDefault();
        //        //2020.06.25增加字段null处理
        //        if (property == null) continue;
        //        // property
        //        //移除查询的值与数据库类型不匹配的数据
        //        object[] values = property.ValidationValueForDbType(x.Value.Split(',')).Where(q => q.Item1).Select(s => s.Item3).ToArray();
        //        if (values == null || values.Length == 0)
        //        {
        //            continue;
        //        }
        //        if (x.DisplayType == HtmlElementType.Contains)
        //            x.Value = string.Join(",", values);
        //        LinqExpressionType expressionType = x.DisplayType.GetLinqCondition();
        //        queryable = LinqExpressionType.In == expressionType
        //                      ? queryable.Where(x.Name.CreateExpression<T>(values, expressionType))
        //                      : queryable.Where(x.Name.CreateExpression<T>(x.Value, expressionType));
        //    }
        //    options.TableName = base.TableName ?? typeof(T).Name;
        //    return options;
        //}

        /// <summary>
        ///treetable 获取子节点数据(2021.05.02)
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("getTreeTableChildrenData")]
        [ApiActionPermission(ActionPermissionOptions.Search)]
        public async Task<ActionResult> GetTreeTableChildrenData(int classificationId)
        {
            //点击节点时，加载子节点数据
            var roleRepository = Bible_ClassificationRepository.Instance.FindAsIQueryable(x => true);
            var rows = await roleRepository.Where(x => x.ParentId == classificationId)
                .Select(s => new
                {
                    s.ClassificationId,
                    s.ParentId,
                    s.Name,
                    s.ClassificationType,
                    s.IsRecommend,
                    s.Url,
                    s.Type,
                    s.Enable,
                    s.CreateDate,
                    s.Creator,
                    s.Modifier,
                    s.ModifyDate,
                    s.OrderNo,
                    s.Level,
                    hasChildren = roleRepository.Any(x => x.ParentId == s.ClassificationId)
                }).ToListAsync();
            return JsonNormal(new { rows });
        }


    }
}
