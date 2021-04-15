/*
 *所有关于Bible_Sponsor_Topic类的业务代码应在此处编写
*可使用repository.调用常用方法，获取EF/Dapper等信息
*如果需要事务请使用repository.DbContextBeginTransaction
*也可使用DBServerProvider.手动获取数据库相关信息
*用户信息、权限、角色等使用UserContext.Current操作
*Bible_Sponsor_TopicService对增、删、改查、导入、导出、审核业务代码扩展参照ServiceFunFilter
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
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace VOL.AppManager.Services
{
    public partial class Bible_Sponsor_TopicService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBible_Sponsor_TopicRepository _repository;//访问数据库

        [ActivatorUtilitiesConstructor]
        public Bible_Sponsor_TopicService(IBible_Sponsor_TopicRepository dbRepository, IHttpContextAccessor httpContextAccessor)
        : base(dbRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = dbRepository;
            //多租户会用到这init代码，其他情况可以不用
            //base.Init(dbRepository);
        }


        public async Task<WebResponseContent> CreatePage(Bible_Sponsor_Topic contract)
        {
            WebResponseContent webResponseContent = WebResponseContent.Instance;
            if (contract == null)
            {
                return webResponseContent.Error("未获取到数据");
            }
            if (!await repository.ExistsAsync(x => x.SponsorTopicId == contract.SponsorTopicId))
            {
                return webResponseContent.Error("请求的数据已发生变化,请刷新页面重新提交");
            }
            string template = FileHelper.ReadFile(@"Template\\AppHtml\\contract.html");
            if (string.IsNullOrEmpty(template))
            {
                return webResponseContent.Error("未获取到页面的模板,请确认模板是否存在");
            }
            string filePath;
            string fileName;
            string urlPath;
            if (!string.IsNullOrEmpty(contract.Content) && contract.DetailUrl?.IndexOf("/") != -1 && contract.DetailUrl?.Split(".").Length == 2)
            {
                var file = contract.DetailUrl.Split("/");
                fileName = file[file.Length - 1];
                filePath = contract.DetailUrl.Replace(fileName, "");
                urlPath = filePath;
            }
            else
            {
                string day = DateTime.Now.ToString("yyyyMMdd");
                fileName = DateTime.Now.ToString("HHmmsss") + new Random().Next(1000, 9999) + ".html";
                urlPath = $"static/news/{day}/";
                filePath = urlPath.MapPath(true);
            }
            string content = template.Replace("{title}", contract.Title).Replace("{date}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Replace("{content}", contract.Content);
            FileHelper.WriteFile((filePath.IndexOf("wwwroot") == -1 ? "wwwroot/" : "") + filePath, fileName, content);
            //更新数据库的url
            contract.DetailUrl = $"{urlPath}{fileName}";//HttpContext.Current.Request.GetAbsoluteUri()+
            repository.Update(contract, x => new { contract.DetailUrl, contract.Content }, true);
            return webResponseContent.OK("面发布成功,可预览看效果", new { url = contract.DetailUrl });
        }


        public override WebResponseContent Upload(List<IFormFile> files)
        {
            LimitUpFileSizee = 100;
            return base.Upload(files);
        }
    }
}
