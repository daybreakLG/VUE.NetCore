
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using VOL.Core.Configuration;
using VOL.Core.Controllers.Basic;
using VOL.Core.DBManager;
using VOL.Core.EFDbContext;
using VOL.Core.Enums;
using VOL.Core.Extensions;
using VOL.Core.Filters;
using VOL.Core.Infrastructure;
using VOL.Core.ObjectActionValidator;
using VOL.Core.Utilities;
using VOL.Entity.AttributeManager;
using VOL.Entity.DomainModels;
using VOL.System.IServices;

namespace VOL.System.Controllers
{
   // [Route("api/User")]
    public partial class Sys_UserController
    {
        [HttpPost, HttpGet, Route("login"), AllowAnonymous]
        [ObjectModelValidatorFilter(ValidatorModel.Login)]
        public async Task<IActionResult> Login([FromBody]LoginInfo loginInfo)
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

        /// <summary>
        /// 忘记密码,发送邮件找回密码
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost, Route("sendMail"), AllowAnonymous]
        public async Task<IActionResult> SendEmail(string email)
        {
            return Json(await Service.SendEmailDefault(email));
        }


        /// <summary>
        /// 注册发送邮件验证码
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost, Route("SendEmailVerificationCode"), AllowAnonymous]
        public async Task<IActionResult> SendEmailVerificationCode(string email)
        { 
            // 设置邮件内容
            var mail = new MailMessage(
                new MailAddress("dangzhang@163.com", "注册"),
                new MailAddress(email)
                );
            mail.Subject = "11111";// subject;
            mail.Body = "123456";// message;
            mail.IsBodyHtml = true;
            mail.BodyEncoding = Encoding.UTF8;
            mail.Priority = MailPriority.High;//邮件优先级
                                              // 设置SMTP服务器
            var smtp = new SmtpClient("smtp.163.com", 25);
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("dangzhang@163.com", "AMWMMQCIOKETNRPO");
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            await smtp.SendMailAsync(mail);

            //SmtpClient client = new SmtpClient();
            //client.Host = "smtp.163.com";//使用163的SMTP服务器发送邮件
            //client.UseDefaultCredentials = true;
            //client.DeliveryMethod = SmtpDeliveryMethod.Network;

            ////163的SMTP服务器需要用163邮箱的用户名和密码作认证，如果没有需要去163申请个,
            ////这里假定你已经拥有了一个163邮箱的账户，用户名为abc，密码为*******
            //MailMessage Message = new MailMessage();
            //Message.From = new MailAddress("dangzhang89@163.com");//这里需要注意，163似乎有规定发信人的邮箱地址必须是163的，而且发信人的邮箱用户名必须和上面SMTP服务器认证时的用户名相同
            //                                                      //因为上面用的用户名abc作SMTP服务器认证，所以这里发信人的邮箱地址也应该写为abc@163.com
            //                                                      //Message.To.Add("183702011@gmail.com");//将邮件发送给Gmail
            //Message.To.Add("183702011@qq.com");//将邮件发送给QQ邮箱
            //Message.Subject = "测试标体";
            //Message.Body = "测试邮件体";
            //Message.SubjectEncoding = Encoding.UTF8;
            //Message.BodyEncoding = Encoding.UTF8;
            //Message.Priority = MailPriority.High;
            //Message.IsBodyHtml = true;
            //try
            //{
            //    client.Credentials = new NetworkCredential("dangzhang89", "AMWMMQCIOKETNRPO");
            //    Console.WriteLine("发送..............");
            //    client.Send(Message);
            //    Console.WriteLine("发送成功..............");
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.InnerException);
            //    Console.WriteLine(e.m);
            //}

            //MailMessage mailMsg = new MailMessage();//实例化对象
            //mailMsg.From = new MailAddress("dangzhang89@163.com", "季某人");//源邮件地址和发件人
            //mailMsg.To.Add(new MailAddress("183702011@qq.com"));//收件人地址
            //mailMsg.Subject = "邮件发送测试";//发送邮件的标题
            //StringBuilder sb = new StringBuilder();
            //sb.Append("测试测试测试测试");
            //sb.Append("嘿嘿");
            //mailMsg.Body = sb.ToString();//发送邮件的内容
            //                             //指定smtp服务地址（根据发件人邮箱指定对应SMTP服务器地址）
            //SmtpClient client = new SmtpClient();//格式：smtp.126.com  smtp.164.com
            //client.Host = "smtp.163.com";
            ////要用587端口
            ////client.Port = 579;//端口
            //                  //加密
            //client.EnableSsl = true;
            //client.UseDefaultCredentials = true;
            ////通过用户名和密码验证发件人身份
            //client.Credentials = new NetworkCredential("dangzhang89", "AMWMMQCIOKETNRPO");
            //AMWMMQCIOKETNRPO
            //IXQLHUFUYHBWBGOR
            //发送邮件

            //try
            //{
            //    client.Send(mailMsg);
            //}
            //catch (SmtpException ex)
            //{
            //    Console.WriteLine("邮件已失败！" + ex.Message);
            //}
            //return Json(WebResponseContent.Instance.OK(null, "邮件已发送，请注意查收!"));
            //MailMessage mailMsg = new MailMessage();//实例化对象
            //mailMsg.From = new MailAddress(AppSetting.Emailsmtp.EmailName, "jerry");//源邮件地址和发件人
            //mailMsg.To.Add(new MailAddress(email));//收件人地址
            //mailMsg.Subject = "邮件发送测试";//发送邮件的标题
            //StringBuilder sb = new StringBuilder();
            //sb.Append("测试测试测试测试");
            //sb.Append("嘿嘿");
            //mailMsg.Body = sb.ToString();//发送邮件的内容
            ////指定smtp服务地址（根据发件人邮箱指定对应SMTP服务器地址）
            //SmtpClient client = new SmtpClient();//格式：smtp.126.com  smtp.164.com
            //client.Host = AppSetting.Emailsmtp.EmailService;//   "smtp.qq.com";
            ////要用587端口
            ////client.Port = int.Parse(AppSetting.Emailsmtp.EmailPort);//587;//端口 
            //client.EnableSsl = true;  //加密
            ////通过用户名和密码验证发件人身份
            //client.Credentials = new NetworkCredential(AppSetting.Emailsmtp.EmailName, AppSetting.Emailsmtp.EmailPass); // 
            //try
            //{
            //    //Console.WriteLine("发送..............");
            //    client.Send(mailMsg);
            //    //Console.WriteLine("邮件已发送，请注意查收！..............");
            //}
            //catch (SmtpException ex)
            //{
            //    Console.WriteLine("邮件已失败！" + ex.Message);
            //}


            // return Json(null);

            return Json(WebResponseContent.Instance.OK(null, "邮件已发送，请注意查收!"));

            ////发件人smtp服务配制
            //SmtpClient client = new SmtpClient(AppSetting.Emailsmtp.EmailService);
            //client.EnableSsl = true;
            ////client.UseDefaultCredentials = false;
            //client.Credentials = new NetworkCredential(AppSetting.Emailsmtp.EmailName, AppSetting.Emailsmtp.EmailPass);


            //// Console.WriteLine(client.SendMailAsync);

            //MailMessage mailMsg = new MailMessage();//实例化对象
            //mailMsg.From = new MailAddress(AppSetting.Emailsmtp.EmailName, "注册中心"); //new MailAddress("183702011@qq.com", "季某人");//源邮件地址和发件人
            //mailMsg.To.Add(new MailAddress(email));//收件人地址
            //mailMsg.Subject = "发送邮件的标题";
            //                          //指定smtp服务地址（根据发件人邮箱指定对应SMTP服务器地址）
            //mailMsg.Body = "123";
            ////是否HTML形式发送  
            //mailMsg.IsBodyHtml = true;
            //try
            //{
            //    Console.WriteLine("发送..............");
            //    client.Send(mailMsg);

            //    Console.WriteLine("邮件已发送，请注意查收！..............");

            //   // return true;
            //}
            //catch (SmtpException ex)
            //{
            //    Console.WriteLine("邮件已失败！" + ex.Message);
            //    //return false;
            //}
            //finally
            //{
            //    mailMsg.Dispose();
            //}



            //return Json(await Service.SendRegisterEmailCodeDefault(email));
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="saveModel"></param>
        /// <returns></returns>
        [HttpPost, Route("register"), AllowAnonymous]
        public async Task<IActionResult> Register([FromBody]SaveModel saveModel)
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
            return Json(await base.Upload(fileInput.ToList()));
        }
     
        /// <summary>
        /// 忘记密码,发送邮件找回密码
        /// </summary>
        // <param name = "email" ></ param >
        /// < returns ></ returns >
        [HttpPost, Route("ModifRest"), AllowAnonymous]
        [ObjectModelValidatorFilter(ValidatorModel.Login)]
        public async Task<IActionResult> Rest([FromBody]ModifyEmailPwd modify)
        {
            return Json(await Service.ModifyEmailPwd(modify.newpassword, modify.password, modify.u, modify.v));
        }
        //public async Task<IActionResult> Rest(string newpassword, string passWord, int u, string v)
        //{
        //    return Json(await Service.ModifyEmailPwd(newpassword, passWord, u, v));
        //}

    }
}
