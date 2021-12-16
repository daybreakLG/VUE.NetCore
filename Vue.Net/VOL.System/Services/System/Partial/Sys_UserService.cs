using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using VOL.Core;
using VOL.Core.BaseProvider;
using VOL.Core.Configuration;
using VOL.Core.Enums;
using VOL.Core.Extensions;
using VOL.Core.ManageUser;
using VOL.Core.Services;
using VOL.Core.Utilities;
using VOL.Entity.DomainModels;
using VOL.System.Repositories;

namespace VOL.System.Services
{
    public partial class Sys_UserService
    {

        protected override void Init(IRepository<Sys_User> repository)
        {
            //2020.08.15
            //开启多租户功能,开启后会对查询、导出、删除、编辑功能同时生效
            //如果只需要对某个功能生效，如编辑，则在重写编辑方法中设置 IsMultiTenancy = true;
            IsMultiTenancy = true;
        }

        /// <summary>
        /// WebApi登陆
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <param name="verificationCode"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> Login(LoginInfo loginInfo, bool verificationCode = true)
        {
            string msg = string.Empty;
            WebResponseContent responseContent = new WebResponseContent();
            //   2020.06.12增加验证码
            IMemoryCache memoryCache = HttpContext.Current.GetService<IMemoryCache>();
            string cacheCode = (memoryCache.Get(loginInfo.UUID) ?? "").ToString();
            if (string.IsNullOrEmpty(cacheCode))
            {
                return responseContent.Error("验证码已失效");
            }
            if (cacheCode.ToLower() != loginInfo.VerificationCode.ToLower())
            {
                memoryCache.Remove(loginInfo.UUID);
                return responseContent.Error("验证码不正确");
            }
            try
            {
                Sys_User user = await repository.FindAsIQueryable(x => x.UserName == loginInfo.UserName).FirstOrDefaultAsync();

                if (user == null || loginInfo.Password.Trim() != (user.UserPwd ?? "").DecryptDES(AppSetting.Secret.User))
                    return responseContent.Error(ResponseType.LoginError);

                if (user.AuditStatus != 1)
                    return responseContent.Error("帐号审核未通过,请联系管理员!");

                string token = JwtHelper.IssueJwt(new UserInfo()
                {
                    User_Id = user.User_Id,
                    UserName = user.UserName,
                    Role_Id = user.Role_Id
                });
                user.Token = token;
                responseContent.Data = new { userId = user.User_Id, token, userName = user.UserTrueName, img = user.HeadImageUrl };
                repository.Update(user, x => x.Token, true);
                UserContext.Current.LogOut(user.User_Id);

                loginInfo.Password = string.Empty;

                return responseContent.OK(ResponseType.LoginSuccess);
            }
            catch (Exception ex)
            {
                msg = ex.Message + ex.StackTrace;
                return responseContent.Error(ResponseType.ServerError);
            }
            finally
            {
                memoryCache.Remove(loginInfo.UUID);
                Logger.Info(LoggerType.Login, loginInfo.Serialize(), responseContent.Message, msg);
            }
        }

        /// <summary>
        ///当token将要过期时，提前置换一个新的token
        /// </summary>
        /// <returns></returns>
        public async Task<WebResponseContent> ReplaceToken()
        {
            WebResponseContent responseContent = new WebResponseContent();
            string error = "";
            UserInfo userInfo = null;
            try
            {
                string requestToken = HttpContext.Current.Request.Headers[AppSetting.TokenHeaderName];
                requestToken = requestToken?.Replace("Bearer ", "");
                if (UserContext.Current.Token != requestToken) return responseContent.Error("Token已失效!");

                if (JwtHelper.IsExp(requestToken)) return responseContent.Error("Token已过期!");

                int userId = UserContext.Current.UserId;
                userInfo = await
                     repository.FindFirstAsync(x => x.User_Id == userId,
                     s => new UserInfo()
                     {
                         User_Id = userId,
                         UserName = s.UserName,
                         UserTrueName = s.UserTrueName,
                         Role_Id = s.Role_Id,
                         RoleName = s.RoleName
                     });

                if (userInfo == null) return responseContent.Error("未查到用户信息!");

                string token = JwtHelper.IssueJwt(userInfo);
                //移除当前缓存
                base.CacheContext.Remove(userId.GetUserIdKey());
                //只更新的token字段
                repository.Update(new Sys_User() { User_Id = userId, Token = token }, x => x.Token, true);
                responseContent.OK(null, token);
            }
            catch (Exception ex)
            {
                error = ex.Message + ex.StackTrace + ex.Source;
                responseContent.Error("token替换出错了..");
            }
            finally
            {
                Logger.Info(LoggerType.ReplaceToeken, ($"用户Id:{userInfo?.User_Id},用户{userInfo?.UserTrueName}")
                    + (responseContent.Status ? "token替换成功" : "token替换失败"), null, error);
            }
            return responseContent;
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> ModifyPwd(string oldPwd, string newPwd)
        {
            oldPwd = oldPwd?.Trim();
            newPwd = newPwd?.Trim();
            string message = "";
            WebResponseContent webResponse = new WebResponseContent();
            try
            {
                if (string.IsNullOrEmpty(oldPwd)) return webResponse.Error("旧密码不能为空");
                if (string.IsNullOrEmpty(newPwd)) return webResponse.Error("新密码不能为空");
                if (newPwd.Length < 6) return webResponse.Error("密码不能少于6位");

                int userId = UserContext.Current.UserId;
                string userCurrentPwd = await base.repository.FindFirstAsync(x => x.User_Id == userId, s => s.UserPwd);

                string _oldPwd = oldPwd.EncryptDES(AppSetting.Secret.User);
                if (_oldPwd != userCurrentPwd) return webResponse.Error("旧密码不正确");

                string _newPwd = newPwd.EncryptDES(AppSetting.Secret.User);
                if (userCurrentPwd == _newPwd) return webResponse.Error("新密码不能与旧密码相同");
                
                repository.Update(new Sys_User
                {
                    User_Id = userId,
                    UserPwd = _newPwd,
                    LastModifyPwdDate = DateTime.Now
                }, x => new { x.UserPwd, x.LastModifyPwdDate }, true);

                webResponse.OK("密码修改成功");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                webResponse.Error("服务器了点问题,请稍后再试");
            }
            finally
            {
                if (message == "")
                {
                    Logger.OK(LoggerType.ApiModifyPwd, "密码修改成功");
                }
                else
                {
                    Logger.Error(LoggerType.ApiModifyPwd, message);
                }
            }
            return webResponse;
        }

        /// <summary>
        /// 直接修改密码
        /// </summary>
        /// <param name="newPwd"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> ModifyEmailPwd(string newPwd, string verifyPwd, int userId, string vcode = "")
        {
            newPwd = newPwd?.Trim();
            string message = "";
            WebResponseContent webResponse = new WebResponseContent();
            try
            {
                if (string.IsNullOrEmpty(verifyPwd)) return webResponse.Error("新密码不能为空");
                if (verifyPwd.Length < 6) return webResponse.Error("密码不能少于6位");

                var current = await base.repository.FindAsIQueryable(x => x.User_Id == userId).Select(s => new { s.User_Id, s.UserName, }).FirstOrDefaultAsync();

                var keyValue = CacheContext.Get(current.User_Id.ToString() + "_" + current.UserName);

                if (vcode != keyValue)
                    return webResponse.Error("验证码已经失效");

                string _newPwd = verifyPwd.EncryptDES(AppSetting.Secret.User);

                await Task.Run(() =>
                {
                    base.repository.Update(new Sys_User
                    {
                        User_Id = userId,
                        UserPwd = _newPwd,
                        LastModifyPwdDate = DateTime.Now
                    }, x => new { x.UserPwd, x.LastModifyPwdDate }, true);
                });
                webResponse.OK("密码修改成功");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                webResponse.Error("服务器了点问题,请稍后再试");
            }
            finally
            {
                if (message == "")
                {
                    Logger.OK(LoggerType.ApiModifyPwd, "密码修改成功");
                }
                else
                {
                    Logger.Error(LoggerType.ApiModifyPwd, message);
                }
            }
            return webResponse;
        }

        /// <summary>
        /// 重置默认密码
        /// </summary>
        /// <param name="newPwd"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> ModifyUserPwd(string newPwd, int userId)
        {
            newPwd = newPwd?.Trim();
            string message = "";
            WebResponseContent webResponse = new WebResponseContent();
            try
            {
                var current = await base.repository.FindAsIQueryable(x => x.User_Id == userId).Select(s => new { s.User_Id, s.UserName, }).FirstOrDefaultAsync();
                string _newPwd = newPwd.EncryptDES(AppSetting.Secret.User);

                await Task.Run(() =>
                {
                    base.repository.Update(new Sys_User
                    {
                        User_Id = userId,
                        UserPwd = _newPwd,
                        LastModifyPwdDate = DateTime.Now
                    }, x => new { x.UserPwd, x.LastModifyPwdDate }, true);
                });
                webResponse.OK("密码重置成功！");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                webResponse.Error("服务器了点问题,请稍后再试");
            }
            finally
            {
                if (message == "")
                {
                    Logger.OK(LoggerType.ApiModifyPwd, "密码修改成功");
                }
                else
                {
                    Logger.Error(LoggerType.ApiModifyPwd, message);
                }
            }
            return webResponse;
        }

        /// <summary>
        /// 个人中心获取当前用户信息
        /// </summary>
        /// <returns></returns>
        public async Task<WebResponseContent> GetCurrentUserInfo()
        {
            var data = await base.repository
                .FindAsIQueryable(x => x.User_Id == UserContext.Current.UserId)
                .Select(s => new
                {
                    s.User_Id,
                    s.Role_Id,
                    s.UserName,
                    s.UserTrueName,
                    s.Address,
                    s.Mobile,
                    s.Email,
                    s.Remark,
                    s.Gender,
                    s.RoleName,
                    s.HeadImageUrl,
                    s.CreateDate,
                    s.BankAccount,
                    s.OpeningBank,
                    s.FrontOfIDCard,
                    s.ReverseOfIDCard
                })
                .FirstOrDefaultAsync();
            return new WebResponseContent().OK(null, data);
        }

        public async Task<WebResponseContent> SendEmailDefault(string email = "")
        {
            string msg = string.Empty;
            WebResponseContent responseContent = new WebResponseContent();
            try
            {
                var current = await base.repository.FindAsIQueryable(x => x.Email == email)
                   .Select(s => new
                   {
                       s.User_Id,
                       s.UserName,
                       s.UserTrueName,
                       s.Address,
                       s.Mobile,
                       s.UserPwd,
                       s.Email,
                       s.Remark,
                       s.Gender,
                       s.RoleName,
                       s.HeadImageUrl,
                       s.CreateDate,
                       s.BankAccount,
                       s.OpeningBank,
                       s.FrontOfIDCard,
                       s.ReverseOfIDCard
                   })
                  .FirstOrDefaultAsync();
                if (current != null)
                {
                    string code = 6.GenerateRandomNumber();
                    //设置过期
                    TimeSpan expiresIn = new TimeSpan(0, AppSetting.RegisterMinutes, 0);

                    var keyValue = CacheContext.Add(current.User_Id.ToString() + "_" + current.UserName, code, expiresIn.Seconds);

                    MailService.SendEmailDefault(current.Email, current.User_Id.ToString(), code, DateTime.Now.ToString());

                    return WebResponseContent.Instance.OK(null, "邮件已发送，请注意查收");
                }
                return WebResponseContent.Instance.OK(null, "未找到邮件帐号");
            }
            catch (Exception ex)
            {
                msg = ex.Message + ex.StackTrace;
                return WebResponseContent.Instance.OK(null, "未找到邮件帐号");
            }
            finally
            {
                Logger.Info(LoggerType.Email, "邮件发送失败" + email, msg);
            }

        }

        /// <summary>
        /// 邮箱,注册验证码
        /// </summary> 
        /// <param name="Email"></param>
        /// <returns></returns>

        public async Task<WebResponseContent> SendRegisterEmailCodeDefault(string email = "")
        {
            string msg = string.Empty;
            WebResponseContent responseContent = new WebResponseContent();
            try
            {
                var current = await base.repository.FindAsIQueryable(x => x.Email == email)
                  .Select(s => new
                  {
                      s.UserName,
                      s.UserTrueName,
                      s.Address,
                      s.UserPwd,
                      s.Email,
                      s.Remark,
                      s.Gender,
                      s.RoleName,
                      s.HeadImageUrl,
                      s.CreateDate
                  })
                  .FirstOrDefaultAsync();
                if (current == null)
                {

                    string code = 6.GenerateRandomNumber();
                    //设置过期
                    TimeSpan expiresIn = new TimeSpan(0, AppSetting.RegisterMinutes, 0);

                    var keyValue = CacheContext.Add(email, code, expiresIn.Seconds);

                    MailService.SendRegisterEmailDefault(email, "用户", code, DateTime.Now.ToString());

                    return WebResponseContent.Instance.OK(null, "邮件已发送，请注意查收!");
                }
                if (current != null)
                {
                    return WebResponseContent.Instance.OK(null, "邮箱已经注册过,请找点击找回密码!");
                }
                return responseContent.OK(null, "邮件已发送，请注意查收");
            }
            catch (Exception ex)
            {
                msg = ex.Message + ex.StackTrace;
                return WebResponseContent.Instance.OK(null, "未找到邮件帐号");
            }
            //finally
            //{
            //    Logger.Info(LoggerType.Email, "邮件发送失败" + email, msg);
            //}

        }

        // <summary>
        // 注册用户，根据实际情况自行处理
        // </summary>
        // <param name = "saveModel" ></ param >
        // < returns ></ returns >
        public async Task<WebResponseContent> Register(SaveModel saveModel)
        {
            var password = "";

            WebResponseContent responseData = new WebResponseContent();
            base.AddOnExecute = (SaveModel userModel) =>
            {

                //先取消注册验证码  邮箱问题
                if (saveModel == null || saveModel.Extra == null)
                    return responseData.Error("请提交验证码参数");

                VerificationCodeExtra tableExtra = saveModel.Extra.ToString().DeserializeObject<VerificationCodeExtra>();
                if (!userModel.MainData.ContainsKey("Email"))
                {
                    return responseData.Error("请填写注册邮箱!");
                }
                string Email = userModel?.MainData?["Email"].ToString();
                var keyValue = CacheContext.Get(Email);
                //不区分大小写
                if (tableExtra.VerificationCode?.ToLower() != keyValue?.ToLower())
                    return responseData.Error("验证码已经失效");

                password = userModel?.MainData?["UserPwd"].ToString();

                //标识缓存已更新
                int roleId = userModel?.MainData?["Role_Id"].GetInt() ?? 0;
                roleId = (roleId == 1 ? 4 : 5);
                var role = Sys_RoleRepository.Instance.FindAsIQueryable(x => x.Role_Id == roleId).FirstOrDefault();
                userModel.MainData["Role_Id"] = roleId;
                userModel.MainData["RoleName"] = role.RoleName;
                return responseData.OK();
            };

            ///生成6位数随机密码
            string pwd = 6.GenerateRandomNumber();
            //在AddOnExecuting之前已经对提交的数据做过验证是否为空
            base.AddOnExecuting = (Sys_User user, object obj) =>
           {
               user.UserName = user.UserName.Trim();

               if (repository.Exists(x => x.UserName == user.UserName))
                   return responseData.Error("用户名已经被注册");
               pwd = password;
               user.UserPwd = user.UserPwd?.EncryptDES(AppSetting.Secret.User) ?? pwd.EncryptDES(AppSetting.Secret.User);
               //设置默认头像
               return responseData.OK();
           };

            base.AddOnExecuted = (Sys_User user, object list) =>
            {
                return responseData.OK($"用户新建成功.帐号{user.UserName}密码{pwd}");
            };
            return base.Add(saveModel); ;
        }

        /// <summary>
        /// 设置固定排序方式及显示用户过滤
        /// </summary>
        /// <param name="pageData"></param>
        /// <returns></returns>
        public override PageGridData<Sys_User> GetPageData(PageDataOptions pageData)
        {
            int roleId = -1;
            //树形菜单传查询角色下所有用户
            if (pageData.Value != null)
            {
                roleId = pageData.Value.ToString().GetInt();
            }
            QueryRelativeExpression = (IQueryable<Sys_User> queryable) =>
            {
                if (roleId <= 0)
                {
                    if (UserContext.Current.IsSuperAdmin) return queryable;
                    roleId = UserContext.Current.RoleId;
                }
                //查看用户时，只能看下自己角色下的所有用户
                List<int> roleIds = Sys_RoleService.Instance.GetAllChildrenRoleId(roleId);
                roleIds.Add(roleId);
                //判断查询的角色是否越权
                if (roleId != UserContext.Current.RoleId && !roleIds.Contains(roleId))
                {
                    roleId = -999;
                }

                return queryable.Where(x => roleIds.Contains(x.Role_Id));
            };
            base.OrderByExpression = x => new Dictionary<object, Core.Enums.QueryOrderBy>() {
                { x.CreateDate, Core.Enums.QueryOrderBy.Desc },
                { x.User_Id,Core.Enums.QueryOrderBy.Desc}
            };
            return base.GetPageData(pageData);
        }

        /// <summary>
        /// 新建用户，根据实际情况自行处理
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        public override WebResponseContent Add(SaveModel saveModel)
        {
            WebResponseContent responseData = new WebResponseContent();
            base.AddOnExecute = (SaveModel userModel) =>
            {
                int roleId = userModel?.MainData?["Role_Id"].GetInt() ?? 0;
                if (roleId > 0)
                {
                    string roleName = GetChildrenName(roleId);
                    if ((!UserContext.Current.IsSuperAdmin && roleId == 1) || string.IsNullOrEmpty(roleName))
                        return responseData.Error("不能选择此角色");
                    //选择新建的角色ID，手动添加角色ID的名称
                    userModel.MainData["RoleName"] = roleName;
                }
                return responseData.OK();
            };


            ///生成6位数随机密码
            string pwd = 6.GenerateRandomNumber();
            //在AddOnExecuting之前已经对提交的数据做过验证是否为空
            base.AddOnExecuting = (Sys_User user, object obj) =>
            {

                user.UserName = user.UserName.Trim();
                if (repository.Exists(x => x.UserName == user.UserName))
                    return responseData.Error("用户名已经被注册");
                user.UserPwd = pwd.EncryptDES(AppSetting.Secret.User);
                //设置默认头像
                return responseData.OK();
            };

            base.AddOnExecuted = (Sys_User user, object list) =>
            {
                return responseData.OK($"用户新建成功.帐号{user.UserName}密码{pwd}");
            };
            return base.Add(saveModel); ;
        }

        /// <summary>
        /// 删除用户拦截过滤
        /// 用户被删除后同时清空对应缓存
        /// </summary>
        /// <param name="keys"></param>
        /// <param name="delList"></param>
        /// <returns></returns>
        public override WebResponseContent Del(object[] keys, bool delList = false)
        {
            base.DelOnExecuting = (object[] ids) =>
            {
                int[] userIds = ids.Select(x => Convert.ToInt32(x)).ToArray();
                //校验只能删除当前角色下能看到的用户
                var xxx = repository.Find(x => userIds.Contains(x.User_Id));
                var delUserIds = repository.Find(x => userIds.Contains(x.User_Id), s => new { s.User_Id, s.Role_Id, s.UserTrueName });
                List<int> roleIds = Sys_RoleService
                   .Instance
                   .GetAllChildrenRoleId(UserContext.Current.RoleId);

                string[] userNames = delUserIds.Where(x => !roleIds.Contains(x.Role_Id))
                 .Select(s => s.UserTrueName)
                 .ToArray();
                if (userNames.Count() > 0)
                {
                    return new WebResponseContent().Error($"没有权限删除用户：{string.Join(',', userNames)}");
                }
                return new WebResponseContent().OK();
            };
            base.DelOnExecuted = (object[] userIds) =>
            {
                var objKeys = userIds.Select(x => x.GetInt().GetUserIdKey());
                base.CacheContext.RemoveAll(objKeys);
                return new WebResponseContent() { Status = true };
            };
            return base.Del(keys, delList);
        }

        private string GetChildrenName(int roleId)
        {
            //只能修改当前角色能看到的用户
            string roleName = Sys_RoleService.Instance.GetAllChildren(UserContext.Current.UserInfo.Role_Id).Where(x => x.Id == roleId)
                .Select(s => s.RoleName).FirstOrDefault();
            return roleName;
        }

        /// <summary>
        /// 修改用户拦截过滤
        /// 
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        public override WebResponseContent Update(SaveModel saveModel)
        {
            WebResponseContent responseContent = new WebResponseContent();
            UserInfo userInfo = UserContext.Current.UserInfo;
            //禁止修改用户名
            base.UpdateOnExecute = (SaveModel saveInfo) =>
            {
                int roleId = saveModel.MainData["Role_Id"].GetInt();
                string roleName = GetChildrenName(roleId);
                saveInfo.MainData.TryAdd("RoleName", roleName);
                if (UserContext.IsRoleIdSuperAdmin(userInfo.Role_Id))
                {
                    if (userInfo.Role_Id == roleId)
                    {
                        saveInfo.MainData["RoleName"] = userInfo.RoleName;
                    }
                    return responseContent.OK();
                }
                if (string.IsNullOrEmpty(roleName)) return responseContent.Error("不能选择此角色");

                return responseContent.OK();
            };
            base.UpdateOnExecuting = (Sys_User user, object obj1, object obj2, List<object> list) =>
            {
                if (user.User_Id == userInfo.User_Id && user.Role_Id != userInfo.Role_Id)
                    return responseContent.Error("不能修改自己的角色");

                var _user = repository.Find(x => x.User_Id == user.User_Id,
                    s => new { s.UserName, s.UserPwd })
                    .FirstOrDefault();
                user.UserName = _user.UserName;
                //Sys_User实体的UserPwd用户密码字段的属性不是编辑，此处不会修改密码。但防止代码生成器将密码字段的修改成了可编辑造成密码被修改
                user.UserPwd = _user.UserPwd;
                return responseContent.OK();
            };
            //用户信息被修改后，将用户的缓存信息清除
            base.UpdateOnExecuted = (Sys_User user, object obj1, object obj2, List<object> List) =>
            {
                base.CacheContext.Remove(user.User_Id.GetUserIdKey());
                return new WebResponseContent(true);
            };
            return base.Update(saveModel);
        }

        /// <summary>
        /// 导出处理
        /// </summary>
        /// <param name="pageData"></param>
        /// <returns></returns>
        public override WebResponseContent Export(PageDataOptions pageData)
        {
            //限定只能导出当前角色能看到的所有用户
            QueryRelativeExpression = (IQueryable<Sys_User> queryable) =>
            {
                if (UserContext.Current.IsSuperAdmin) return queryable;
                List<int> roleIds = Sys_RoleService
                 .Instance
                 .GetAllChildrenRoleId(UserContext.Current.RoleId);
                return queryable.Where(x => roleIds.Contains(x.Role_Id) || x.User_Id == UserContext.Current.UserId);
            };

            base.ExportOnExecuting = (List<Sys_User> list, List<string> ignoreColumn) =>
            {
                if (!ignoreColumn.Contains("Role_Id"))
                {
                    ignoreColumn.Add("Role_Id");
                }
                if (!ignoreColumn.Contains("RoleName"))
                {
                    ignoreColumn.Remove("RoleName");
                }
                WebResponseContent responseData = new WebResponseContent(true);
                return responseData;
            };
            return base.Export(pageData);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> SetUserRole(int id, int roleId)
        {
            UserInfo userInfo = UserContext.Current.UserInfo;
            return await Task.Run(() =>
            {
                WebResponseContent webResponse = repository.DbContextBeginTransaction(() =>
                {
                    var userInfo = repository.FindAsIQueryable(x => x.User_Id == id).FirstOrDefault();

                    //切换角色,是缓存失效
                    string field = $"{userInfo.User_Id}-{userInfo.UserName}-{userInfo.AppType}";
                    RedisHelper.HDelAsync(CacheKeys.UserLoginTokenHashKey, field);
                   
                    //await RedisHelper.HDelAsync(CacheKeys.WeiXinTokenHashKey, "weixinToken", dto);

                    if (userInfo != null)
                    {
                        userInfo.Role_Id = roleId;
                        repository.Update(userInfo, true);

                        //切换角色,是缓存失效
                        string field = $"{userInfo.User_Id}-{userInfo.UserName}-{userInfo.AppType}";
                        RedisHelper.HDelAsync(CacheKeys.UserLoginTokenHashKey, field);

                    }
                    var isdel = RedisHelper.HDel(CacheKeys.UserLoginTokenHashKey, field);

                    return new WebResponseContent().OK("设置成功!");
                });
                //判断事务是否执行成功
                if (webResponse.Status)
                {
                    webResponse.Message = "设置成功！";
                    webResponse.OK();
                    return webResponse;
                }
                else
                {
                    webResponse.Message = "设置失败！";
                    webResponse.Error();
                    return webResponse;
                }
            });

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<WebResponseContent> SetEnable(int id,int enable)
        {
            UserInfo userInfo = UserContext.Current.UserInfo;
            return await Task.Run(() =>
            {
                WebResponseContent webResponse = repository.DbContextBeginTransaction(() =>
                {
                    var userInfo = repository.FindAsIQueryable(x => x.User_Id == id).FirstOrDefault();

                    if (userInfo != null)
                    {
                        userInfo.Enable = enable;
                        repository.Update(userInfo, true);
                    }
                    return new WebResponseContent().OK("操作成功!");
                });
                //判断事务是否执行成功
                if (webResponse.Status)
                {
                    webResponse.Message = "操作成功！";
                    webResponse.OK();
                    return webResponse;
                }
                else
                {
                    webResponse.Message = "操作失败！";
                    webResponse.Error();
                    return webResponse;
                }
            });

        }

    }

    public class VerificationCodeExtra
    {
        /// <summary>
        /// 验证码
        /// </summary>
        public string VerificationCode { get; set; }

    }

}

