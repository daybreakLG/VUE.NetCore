using System;
using System.IO;

using Microsoft.Extensions.Configuration;

using Qiniu.Common;
using Qiniu.Http;
using Qiniu.IO;
using Qiniu.IO.Model;
using Qiniu.Util;

namespace VOL.Core.Quniu
{
    /// <summary>
    /// 七牛云
    /// </summary>
    public class QiniuUploader
    {
        private readonly string access;
        private readonly string secret;
        private readonly UploadManager uploader;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        public QiniuUploader(IConfiguration configuration)
        {
            this.access = configuration.GetSection("Qiniu").GetValue<string>("Access");
            this.secret = configuration.GetSection("Qiniu").GetValue<string>("Secret");
            this.uploader = new UploadManager();

            Config.SetZone(Enum.Parse<ZoneID>(configuration.GetSection("Qiniu").GetValue<string>("Zone")), true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bucket"></param>
        /// <param name="data"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public string Upload(string bucket, byte[] data, string filename = null)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                filename = Utils.Hash(data);
            }

            var result = this.uploader.UploadData(data, filename, this.GetUploadToken(bucket));

            return this.ResultHandle(result, filename);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bucket"></param>
        /// <param name="localFile"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public string Upload(string bucket, string localFile, string filename = null)
        {
            if (string.IsNullOrWhiteSpace(localFile))
            {
                throw new ArgumentNullException(nameof(localFile), "需要上传的文件路径不能为null");
            }

            if (string.IsNullOrWhiteSpace(filename))
            {
                filename = Utils.Hash(localFile) + Path.GetExtension(localFile);
            }

            var result = this.uploader.UploadFile(localFile, filename, this.GetUploadToken(bucket));

            return this.ResultHandle(result, filename);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bucket"></param>
        /// <param name="stream"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public string Upload(string bucket, Stream stream, string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentNullException(nameof(filename), "需要指定文件名称");
            }

            var result = this.uploader.UploadStream(stream, filename, this.GetUploadToken(bucket));

            return this.ResultHandle(result, filename);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bucket"></param>
        /// <returns></returns>
        public string GetUploadToken(string bucket)
        {
            var putPolicy = new PutPolicy
            {
                Scope = bucket
            };

            // 上传策略有效期(对应于生成的凭证的有效期)          
            putPolicy.SetExpires(24 * 60 * 60);

            // 生成上传凭证，参见      
            var mac = new Mac(this.access, this.secret);
            return Auth.CreateUploadToken(mac, putPolicy.ToJsonString());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public string GetDownloadUrl(string url)
        {
            var mac = new Mac(this.access, this.secret);

            return DownloadManager.CreateSignedUrl(mac, url);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        private string ResultHandle(HttpResult result, string filename)
        {
            if (result.Code == 200)
            {
                return filename;
            }
            else
            {
                throw new Exception($"文件上传失败。{result.Text}");
            }
        }
    }
}
