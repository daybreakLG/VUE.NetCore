
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using VOL.Core.Configuration;
using VOL.Core.Extensions;
using VOL.Core.Filters;
using VOL.Core.ManageUser;
using VOL.Core.ObjectActionValidator;
using VOL.Core.Utilities;
using VOL.Entity.DomainModels;
using VOL.System.IRepositories;
using VOL.System.Repositories;

namespace VOL.System.Controllers
{
    // [Route("api/User")]
    public partial class Sys_UserController
    {
        [HttpPost, HttpGet, Route("login"), AllowAnonymous]
        [ObjectModelValidatorFilter(ValidatorModel.Login)]
        public async Task<IActionResult> Login([FromBody] LoginInfo loginInfo)
        {
            return Json(await Service.Login(loginInfo));
        }

        [HttpPost, Route("replaceToken"), AllowAnonymous]
        public async Task<IActionResult> ReplaceToken()
        {
            return Json(await Service.ReplaceToken());
        }

        [HttpPost, Route("modifyPwd")]
        [ApiActionPermission]
        //通过ObjectGeneralValidatorFilter校验参数，不再需要if esle判断OldPwd与NewPwd参数
        [ObjectGeneralValidatorFilter(ValidatorGeneral.OldPwd, ValidatorGeneral.NewPwd)]
        public async Task<IActionResult> ModifyPwd(string oldPwd, string newPwd)
        {
            return Json(await Service.ModifyPwd(oldPwd, newPwd));
        }

        [HttpPost, Route("getCurrentUserInfo")]
        public async Task<IActionResult> GetCurrentUserInfo()
        {
            return Json(await Service.GetCurrentUserInfo());
        }

        //只能超级管理员才能修改密码
        //2020.08.01增加修改密码功能
        [HttpPost, Route("modifyUserPwd"), ApiActionPermission(ActionRolePermission.SuperAdmin)]
        public IActionResult ModifyUserPwd(string password, string userName)
        {
            WebResponseContent webResponse = new WebResponseContent();
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(userName))
            {
                return Json(webResponse.Error("参数不完整"));
            }
            if (password.Length < 6) return Json(webResponse.Error("密码长度不能少于6位"));

            ISys_UserRepository repository = Sys_UserRepository.Instance;
            Sys_User user = repository.FindFirst(x => x.UserName == userName);
            if (user == null)
            {
                return Json(webResponse.Error("用户不存在"));
            }
            user.UserPwd = password.EncryptDES(AppSetting.Secret.User);
            repository.Update(user, x => new { x.UserPwd }, true);
            //如果用户在线，强制下线
            UserContext.Current.LogOut(user.User_Id);
            return Json(webResponse.OK("密码修改成功"));
        }

        /// <summary>
        /// 2020.06.15增加登陆验证码
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("getVierificationCode"), AllowAnonymous]
        public IActionResult GetVierificationCode()
        {
            string code = VierificationCode.RandomText();
            var data = new
            {
                img = VierificationCode.CreateBase64Imgage(code),
                uuid = Guid.NewGuid()
            };
            HttpContext.GetService<IMemoryCache>().Set(data.uuid.ToString(), code, new TimeSpan(0, 5, 0));
            return Json(data);
        }

        /// <summary>
        /// 忘记密码,发送邮件找回密码
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet, Route("sendMail"), AllowAnonymous]
        public async Task<IActionResult> SendEmail(string email)
        {
            return Json(await Service.SendEmailDefault(email));
        }


        /// <summary>
        /// 注册发送邮件验证码
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet, Route("SendEmailVerificationCode"), AllowAnonymous]
        public async Task<IActionResult> SendEmailVerificationCode(string email)
        {
            return Json(await Service.SendRegisterEmailCodeDefault(email));
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        [HttpPost, Route("register"), AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] SaveModel saveModel)
        {
            return Json(await Service.Register(saveModel));
        }

        /// <summary>
        /// 用户注册上传文件
        /// </summary>
        /// <param name="fileInput"></param>
        /// <returns></returns>
        [HttpPost, Route("registerUpload"), AllowAnonymous]
        public async Task<IActionResult> RegisterUpload(IEnumerable<IFormFile> fileInput)
        {
            return Json(base.Upload(fileInput.ToList()));
        }

        /// <summary>
        /// 邮件验证码,重置忘记密码
        /// </summary>
        // <param name = "email" ></ param >
        /// < returns ></ returns >
        [HttpPost, Route("ModifRest"), AllowAnonymous]
        [ObjectModelValidatorFilter(ValidatorModel.Login)]
        public async Task<IActionResult> Rest([FromBody] ModifyEmailPwd modify)
        {
            return Json(await Service.ModifyEmailPwd(modify.newpassword, modify.password, modify.u, modify.v));
        }

        //[HttpPost, Route("ModifyResetPwd"), ApiActionPermission(ActionRolePermission.Admin)]
        //public async Task<IActionResult> ModifyResetPwd(string v)
        //{
        //    return Json(await Service.ModifyEmailPwd(newpassword, passWord, u, v));
        //}

        [HttpPost, Route("ModifyResetPwd"), ApiActionPermission(ActionRolePermission.Admin)]
        public async Task<IActionResult> ModifyUserPwdAsync(int userId)
        {
            return Json(await Service.ModifyUserPwd("12345678", userId));
        }

        [HttpGet, Route("Settlement"), AllowAnonymous]
        public async Task<IActionResult> Settlement(int id,int roleId)
        {
            return Json(await Service.SetUserRole(id,roleId));
        }
    }
}
