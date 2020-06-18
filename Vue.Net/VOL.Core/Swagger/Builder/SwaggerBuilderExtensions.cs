using Microsoft.AspNetCore.Builder;
using System;
using System.Linq;
using System.Reflection;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Http; 

namespace VOL.Core.Swagger
{
    public static class SwaggerBuilderExtensions
    {
        public static IApplicationBuilder UseSwaggerCustom(this IApplicationBuilder app, CustsomSwaggerOptions options)
        {
            app.UseSwaggerCustomAuth(options)
            .UseSwagger(opt =>
            {
                if (options.UseSwaggerAction == null) return;
                options.UseSwaggerAction(opt);
            })
            .UseSwaggerUI(c =>
            {
                c.RoutePrefix = options.RoutePrefix;
                c.DocumentTitle = options.ProjectName;
                if (options.UseCustomIndex)
                {
                    c.UseCustomSwaggerIndex();
                }
                if (options.SwaggerAuthList.Count > 0)
                {
                    c.ConfigObject.DeepLinking = true;
                    c.ConfigObject.OAuth2RedirectUrl = $"/{options.RoutePrefix}/logout";
                }

                //var currentAssembly = typeof(CustsomSwaggerOptions).GetTypeInfo().Assembly;
                //c.IndexStream = () => currentAssembly.GetManifestResourceStream("VOL.Core.Swagger.index.html");
                ////访问swagger UI的路由，如http://localhost:<port>/swagger
                ////默认是swagger
                //c.RoutePrefix = string.Empty;
                //c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                //c.DefaultModelsExpandDepth(-1); //设置为 - 1 可不显示models
                //c.DocExpansion(DocExpansion.None); //设置为none可折叠所有方法



                //遍历ApiGroupNames所有枚举值生成接口文档，Skip(1)是因为Enum第一个FieldInfo是内置的一个Int值
                typeof(ApiGroupNames).GetFields().Skip(1).ToList().ForEach(f =>
                {
                    //获取枚举值上的特性
                    var info = f.GetCustomAttributes(typeof(GroupInfoAttribute), false).OfType<GroupInfoAttribute>().FirstOrDefault();
                    c.SwaggerEndpoint($"/swagger/{f.Name}/swagger.json", info != null ? info.Title : f.Name);
                    // var currentAssembly = typeof(CustsomSwaggerOptions).GetTypeInfo().Assembly;
                    // c.IndexStream = () => currentAssembly.GetManifestResourceStream($"{currentAssembly.GetName().Name}.Swagger.index.html");
                    // c.IndexStream = () => GetType().GetTypeInfo().Assembly.GetManifestResourceStream($"VOL.Core.Swagger.index.html");
                });

                c.SwaggerEndpoint("/swagger/NoGroup/swagger.json", "无分组");
               
                options.UseSwaggerUIAction?.Invoke(c);
            });

            return app;
        }
        private const string SWAGGER_ATUH_COOKIE = nameof(SWAGGER_ATUH_COOKIE);
        private static IApplicationBuilder UseSwaggerCustomAuth(this IApplicationBuilder app, CustsomSwaggerOptions options)
        {
            if (options?.SwaggerAuthList.Count == 0)
                return app;
            var currentAssembly = typeof(CustsomSwaggerOptions).GetTypeInfo().Assembly;
            app.Use(async (context, next) =>
            {
                var _method = context.Request.Method.ToLower();
                var _path = context.Request.Path.Value;
                if (_path.IndexOf($"/{options.RoutePrefix}") != 0)
                {
                    await next();
                    return;
                }
                else if (_path == $"/{options.RoutePrefix}/login.html")
                {
                    //登录
                    if (_method == "get")
                    {
                        //使用登录页
                        context.Response.WriteSwaggerPage("login");
                        return;
                    }
                    else if (_method == "post")
                    {
                        var userModel = new CustomSwaggerAuth(context.Request.Form["userName"], context.Request.Form["userPwd"]);
                        if (!options.SwaggerAuthList.Any(e => e.UserName == userModel.UserName && e.UserPwd == userModel.UserPwd))
                        {
                            await context.Response.WriteAsync("login error!");
                            return;
                        }
                        //context.Response.Cookies.Append("swagger_auth_name", userModel.UserName);
                        context.Response.Cookies.Append(SWAGGER_ATUH_COOKIE, userModel.AuthStr, new CookieOptions()
                        {
                            Expires = DateTime.Now.AddMonths(1)
                        });
                        context.Response.Redirect($"/{options.RoutePrefix}");
                        return;
                    }
                }
                else if (_path == $"/{options.RoutePrefix}/logout")
                {
                    //退出
                    context.Response.Cookies.Delete(SWAGGER_ATUH_COOKIE);
                    context.Response.Redirect($"/{options.RoutePrefix}/login.html");
                    return;
                }
                else
                {
                    if (!options.SwaggerAuthList.Any(s => !string.IsNullOrEmpty(s.AuthStr) && s.AuthStr == context.Request.Cookies[SWAGGER_ATUH_COOKIE]))
                    {
                        context.Response.Redirect($"/{options.RoutePrefix}/login.html");
                        return;
                    }
                }
                await next();
            });
            return app;
        }

        /// <summary>
        /// 使用自定义首页
        /// </summary>
        /// <returns></returns>
        public static void UseCustomSwaggerIndex(this SwaggerUIOptions c)
        {
            var currentAssembly = typeof(CustsomSwaggerOptions).GetTypeInfo().Assembly;
            c.IndexStream = () => currentAssembly.GetManifestResourceStream($"{currentAssembly.GetName().Name}.Swagger.index.html");
        }

        /// <summary>
        /// 使用登录页
        /// </summary>
        /// <returns></returns>
        public static void WriteSwaggerPage(this HttpResponse response, string page)
        {
            var currentAssembly = typeof(CustsomSwaggerOptions).GetTypeInfo().Assembly;
            
            var stream = currentAssembly.GetManifestResourceStream($"{currentAssembly.GetName().Name}.Swagger.{page}.html");
            byte[] buffer = new byte[stream.Length];
            stream.Read(buffer, 0, buffer.Length);
            response.ContentType = "text/html;charset=utf-8";
            response.StatusCode = StatusCodes.Status200OK;
            response.Body.WriteAsync(buffer, 0, buffer.Length);
        }
    }
}
