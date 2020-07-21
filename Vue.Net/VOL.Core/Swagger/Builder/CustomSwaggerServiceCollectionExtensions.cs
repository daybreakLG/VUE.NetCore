using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.OpenApi.Models;
using System.Linq;
using System.IO;
using VOL.Core.Configuration;
using System.Collections.Generic;

namespace VOL.Core.Swagger
{
    public static class CustomSwaggerServiceCollectionExtensions
    {
        public static IServiceCollection AddSwaggerCustom(this IServiceCollection services, CustsomSwaggerOptions Options)
        {
            #region Swagger 文档分组
            services.AddSwaggerGen(c =>
            {

                // c.SwaggerDoc("v1", new OpenApiInfo { Title = "P.Core后台Api", Version = "v1" });
                //遍历ApiGroupNames所有枚举值生成接口文档，Skip(1)是因为Enum第一个FieldInfo是内置的一个Int值
                typeof(ApiGroupNames).GetFields().Skip(1).ToList().ForEach(f =>
                {
                    //获取枚举值上的特性
                    var info = f.GetCustomAttributes(typeof(GroupInfoAttribute), false).OfType<GroupInfoAttribute>().FirstOrDefault();
                    c.SwaggerDoc(f.Name, new OpenApiInfo
                    {
                        Title = info?.Title,
                        Version = info?.Version,
                        Description = info?.Description
                    });
                });
                //没有加特性的分到这个NoGroup上
                c.SwaggerDoc("NoGroup", new OpenApiInfo
                {
                    Title = "无分组"
                });
                //判断接口归于哪个分组
                c.DocInclusionPredicate((docName, apiDescription) =>
                {
                    if (docName == "NoGroup")
                    {
                        //当分组为NoGroup时，只要没加特性的都属于这个组
                        return string.IsNullOrEmpty(apiDescription.GroupName);
                    }
                    else
                    {
                        return apiDescription.GroupName == docName;
                    }
                });
                // c.SchemaFilter

                c.DocumentFilter<HiddenApiFilter>();//过滤的核心filter

                //方法自动加载注释 方式:1
                //var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                //var xmlFile = AppDomain.CurrentDomain.FriendlyName + ".xml";
                //var xmlPath = Path.Combine(baseDirectory, xmlFile);
                //c.IncludeXmlComments(xmlPath);

                // //controller及action注释 方式:1
                foreach (var name in Directory.GetFiles(AppContext.BaseDirectory, "*.*", SearchOption.AllDirectories).Where(f => Path.GetExtension(f).ToLower() == ".xml"))
                {
                    c.IncludeXmlComments(name, includeControllerXmlComments: true);
                }


                //密钥 ?
                //var security = new Dictionary<string, IEnumerable<string>>
                //{ {
                //        AppSetting.Secret.Issuer,
                //        new string[] { }
                //    }};

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Description = "JWT授权token前面需要加上字段Bearer与一个空格,如Bearer token",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });

                //设置请求带上Token
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            })
           .AddControllers()
           .ConfigureApiBehaviorOptions(options =>
           {
               options.SuppressConsumesConstraintForFormFileParameters = true;
               options.SuppressInferBindingSourcesForParameters = true;
               options.SuppressModelStateInvalidFilter = true;
               options.SuppressMapClientErrors = true;
               options.ClientErrorMapping[404].Link =
                   "https://*/404";
           });

            #endregion
            return services;
        }
    }
}
