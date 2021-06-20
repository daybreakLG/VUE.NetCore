using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace VOL.Entity.DomainModels
{
    public class LoginInfo
    {


        [Display(Name = "用户名")]
        [MaxLength(50)]
        [Required(ErrorMessage = "用户名不能为空")]
        public string UserName { get; set; }
        [MaxLength(50)]
        [Display(Name = "密码")]
        [Required(ErrorMessage = "密码不能为空")]
        public string Password { get; set; }
        [MaxLength(6)]
        [Display(Name = "验证码")]
        [Required(ErrorMessage = "验证码不能为空")]
        public string VerificationCode { get; set; }
        [Required(ErrorMessage = "参数不完整")]
        /// <summary>
        /// 2020.06.12增加验证码
        /// </summary>
        public string UUID { get; set; }
        /// <summary>
        /// 浏览器类型 
        /// </summary>
        public string BrowserType { get; set; }
    }

    public class ModifyEmailPwd
    {

        [Display(Name = "新密码")]
        [MaxLength(50)]
        [Required(ErrorMessage = "密码不能为空")]
        public string newpassword { get; set; }
        [MaxLength(50)]
        [Display(Name = "确认密码")]
        [Required(ErrorMessage = "密码不能为空")]
        public string password { get; set; }
        [MaxLength(6)]
        [Display(Name = "帐号")]
        [Required(ErrorMessage = "帐号不能为空")]
        public int u { get; set; }
        [MaxLength(6)]
        [Display(Name = "验证码")]
        [Required(ErrorMessage = "验证码不能为空")]
        public string v { get; set; }
    }
}
