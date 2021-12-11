
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

using VOL.Core.CacheManager;
using VOL.Core.Configuration;
using VOL.Core.Controllers.Basic;
using VOL.Core.DBManager;
using VOL.Core.EFDbContext;
using VOL.Core.Enums;
using VOL.Core.Extensions;
using VOL.Core.Filters;
using VOL.Core.Infrastructure;
using VOL.Core.ManageUser;
using VOL.Core.ObjectActionValidator;
using VOL.Core.Services;
using VOL.Core.Utilities;
using VOL.Entity.AttributeManager;
using VOL.Entity.DomainModels;
using VOL.System.IRepositories;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/User")]
    public partial class Sys_UserController
    {
        private readonly ISys_UserRepository _userRepository;
        private readonly ICacheService _cache;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="userRepository"></param>
        /// <param name="cahce"></param>
        [ActivatorUtilitiesConstructor]
        public Sys_UserController(ISys_UserService userService, ISys_UserRepository userRepository, ICacheService cahce)
          : base(userService)
        {
            _userRepository = userRepository;
            _cache = cahce;
        }

        [HttpPost, HttpGet, Route("login"), AllowAnonymous]
        [ObjectModelValidatorFilter(ValidatorModel.Login)]
        public async Task<IActionResult> Login([FromBody] LoginInfo loginInfo)
        {
            return Json(await Service.Login(loginInfo));
        }

        private readonly ConcurrentDictionary<int, object> _lockCurrent = new ConcurrentDictionary<int, object>();
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("replaceToken")]
        public IActionResult ReplaceToken()
        {
            WebResponseContent responseContent = new WebResponseContent();
            string error = "";
            string key = $"rp:Token:{UserContext.Current.UserId}";
            UserInfo userInfo = null;
            try
            {
                //如果5秒内替换过token,直接使用最新的token(防止一个页面多个并发请求同时替换token导致token错位)
                if (_cache.Exists(key))
                {
                    return Json(responseContent.OK(null, _cache.Get(key)));
                }
                var _obj = _lockCurrent.GetOrAdd(UserContext.Current.UserId, new object() { });
                lock (_obj)
                {
                    if (_cache.Exists(key))
                    {
                        return Json(responseContent.OK(null, _cache.Get(key)));
                    }
                    string requestToken = HttpContext.Request.Headers[AppSetting.TokenHeaderName];
                    requestToken = requestToken?.Replace("Bearer ", "");

                    if (JwtHelper.IsExp(requestToken)) return Json(responseContent.Error("Token已过期!"));

                    int userId = UserContext.Current.UserId;

                    userInfo = _userRepository.FindAsIQueryable(x => x.User_Id == userId).Select(
                             s => new UserInfo()
                             {
                                 User_Id = userId,
                                 UserName = s.UserName,
                                 UserTrueName = s.UserTrueName,
                                 Role_Id = s.Role_Id,
                                 RoleName = s.RoleName
                             }).FirstOrDefault();

                    if (userInfo == null) return Json(responseContent.Error("未查到用户信息!"));

                    string token = JwtHelper.IssueJwt(userInfo);
                    //移除当前缓存
                    _cache.Remove(userId.GetUserIdKey());
                    //只更新的token字段
                    _userRepository.Update(new Sys_User() { User_Id = userId, Token = token }, x => x.Token, true);
                    //添加一个5秒缓存
                    _cache.Add(key, token, 5);
                    responseContent.OK(null, token);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message + ex.StackTrace;
                responseContent.Error("token替换异常");
            }
            finally
            {
                _lockCurrent.TryRemove(UserContext.Current.UserId, out object val);
                string _message = $"用户{userInfo?.User_Id}_{userInfo?.UserTrueName},({(responseContent.Status ? "token替换成功" : "token替换失败")})";
                Logger.Info(LoggerType.ReplaceToeken, _message, null, error);
            }
            return Json(responseContent);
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost, Route("ModifyResetPwd"), ApiActionPermission(ActionRolePermission.Admin)]
        public async Task<IActionResult> ModifyUserPwdAsync(int userId)
        {
            return Json(await Service.ModifyUserPwd("12345678", userId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet, Route("Settlement")]//, AllowAnonymous]
        public async Task<IActionResult> Settlement(int id, int roleId)
        {
            return Json(await Service.SetUserRole(id, roleId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enable"></param>
        /// <returns></returns>

        [HttpGet, Route("SetEnable"), AllowAnonymous]
        public async Task<IActionResult> SetEnable(int id,int enable)
        {
            return Json(await Service.SetEnable(id, enable));

        }

    }
}