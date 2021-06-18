using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using VOL.Core.Filters;
using VOL.Core.Quniu;
using VOL.Core.Utilities;

namespace VOL.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [JWTAuthorize]
    [Route("/api/Qiniu")]
    public class QiniuController : Controller
    {
        //private readonly AdminUserSection user;
        private readonly QiniuUploader qiniuUploader;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="qiniuUploader"></param>
        public QiniuController(QiniuUploader qiniuUploader)
        {
            this.qiniuUploader = qiniuUploader;
        }

        /// <summary>
        /// 获取七牛token
        /// </summary>
        /// <param name="bucket"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUploadToken")]
        public WebResponseContent GetUploadToken(string bucket)
        {
            var response = new WebResponseContent { };
            if (bucket == null)
            {
                response.Message = "参数不能为空";
                response.Status = false;
                return response;
            }
            // response.Code = CommonConstants.SuccessCode;
            response.Data = this.qiniuUploader.GetUploadToken(bucket);
            response.Status = true;
            return response;
        }

        // public IActionResult Upload(string bucket, string domain, IFormCollection form)
        // public async Task<ResponseContext<string>> Upload(string bucket, string domain, List<IFormFile> files)

        /// <summary>
        ///  文件上传
        /// </summary>
        /// <param name="bucket">空间</param>
        /// <param name="domain">域名</param>
        /// <param name="files">域名</param>
        /// <returns></returns>
        [HttpPost]
        public WebResponseContent Upload(string bucket, string domain, List<IFormFile> files)
        {
            var response = new WebResponseContent { };
            foreach (var file in files)
            {
                using (var stream = file.OpenReadStream())
                {
                    var filename = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    this.qiniuUploader.Upload(bucket, stream, filename);
                    response.Data = new
                    {
                        error = 0,
                        url = $"{domain.TrimEnd('/')}/{filename}"
                    };
                }
            }
            return response;
        }

        //[HttpPost]
        //public WebResponseContent Upload(string bucket, string domain, List<IFormFile> files)
        //{
        //    var response = new WebResponseContent { };
        //    foreach (var file in files)
        //    {
        //        using (var stream = file.OpenReadStream())
        //        {
        //            var filename = Guid.NewGuid() + Path.GetExtension(file.FileName);
        //            this.qiniuUploader.Upload(bucket, stream, filename);
        //            response.Data = new
        //            {
        //                filename,
        //                uploaded = 1,
        //                url = $"{domain.TrimEnd('/')}/{filename}"
        //            };
        //        }
        //    }
        //    return response;
        //}

        ///// <summary>
        ///// 获取下载地址
        ///// </summary>
        ///// <param name = "url" ></param>
        ///// <returns></returns >
        //[HttpGet]
        //public async Task<IActionResult> GetDownloadUrl(string url)
        //{
        //    var response = new WebResponseContent { };
        //    if (url == null)
        //    {
        //        response.Message = "参数不能为空";
        //        response.Data = "";
        //        return (IActionResult)response;
        //    }
        //    response.Data = this.qiniuUploader.GetDownloadUrl(url);
        //    return (IActionResult)response;
        //    //return Redirect(this.qiniuUploader.GetDownloadUrl(url));
        //}

        /// <summary>
        /// 获取视频,获取七牛视频播放地址
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        //[HttpGet, Route("GetVideoPlay")]
        //public IActionResult GetVideoPlay(string url)
        //{
        //    return Content("{\"url\":\"" + this.qiniuUploader.GetDownloadUrl(url) + "\"}", "application/json");
        //}

        /// <summary>
        /// 播放地址
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        [HttpGet, Route("GetVideoPlay")]
        public WebResponseContent GetVideoPlay(string url)
        {
            var response = new WebResponseContent { };
            if (url == null)
            {
                response.Message = "参数不能为空";
                response.Status = false;
                return response;
            }
            response.Data = this.qiniuUploader.GetDownloadUrl(url);
            response.Status = true;
            return response;
        }
    }
}
