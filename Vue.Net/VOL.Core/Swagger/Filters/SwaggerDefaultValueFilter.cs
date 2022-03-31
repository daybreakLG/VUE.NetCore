using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace VOL.Core.Swagger
{
    /// <summary>
    /// 添加swagger接口版本默认值
    /// </summary>
    public class SwaggerDefaultValueFilter : IDocumentFilter
    {

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // REF: https://github.com/domaindrivendev/Swashbuckle.AspNetCore/issues/412
            // REF: https://github.com/domaindrivendev/Swashbuckle.AspNetCore/pull/413
            foreach (var parameter in operation.Parameters.OfType<Swashbuckle.AspNetCore.Swagger.ISwaggerProvider>())
            {
                //var description = context.ApiDescription.ParameterDescriptions.FirstOrDefault(p => p.Name == parameter.Name);
                //if (description == null)
                //    return;
                //if (parameter.Description == null)
                //{
                //    parameter.Description = description.ModelMetadata.Description;
                //}

                //if (description.RouteInfo != null)
                //{
                //    parameter.Required |= !description.RouteInfo.IsOptional;
                //    if (parameter.Default == null)
                //        parameter.Default = description.RouteInfo.DefaultValue;
                //}
                //else
                //{
                //    parameter.Required = description.ModelMetadata.IsRequired;
                //}
            }
        }

        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            foreach (ApiDescription apiDescription in context.ApiDescriptions)
            {
                //if (apiDescription.TryGetMethodInfo(out MethodInfo method))
                //{
                //    if (method.ReflectedType.CustomAttributes.Any(t => t.AttributeType == typeof(HiddenApiAttribute))
                //            || method.CustomAttributes.Any(t => t.AttributeType == typeof(HiddenApiAttribute)))
                //    {
                //        string key = "/" + apiDescription.RelativePath;
                //        if (key.Contains("?"))
                //        {
                //            int idx = key.IndexOf("?", System.StringComparison.Ordinal);
                //            key = key.Substring(0, idx);
                //        }
                //        swaggerDoc.Paths.Remove(key);
                //    }
                //}
            }
        }


    }
}
