<template>
  <div class="tm-bg" style="height: 100%; width: 100%;">
    <!-- <div class="log-bg"></div> -->
    <div class="login-contianer">
      <div class="login-project">
        <span class="project-name large">密码重置</span>
        <!-- <span class="desc">密码修改</span> -->
      </div>
      <div class="login-form">
        <Menu mode="horizontal" style="margin-bottom: 30px;" active-name="1">
          <MenuItem name="1">
            <Icon type="md-contacts" />密码修改
          </MenuItem>
        </Menu>
        <div class="form-user">
          <div class="item">
            <div class="f-text">
              <label>
                <Icon type="ios-people" :size="20" />新&nbsp;密&nbsp;码：
              </label>
            </div>
            <div class="f-input">
              <input type="password" v-model="userInfo.newpassword" placeholder="输入新密码" />
            </div>
            <div class="f-remove" @click="userInfo.newpassword=''">
               <Icon type="ios-lock" :size="20" />
            </div>
          </div>
          <div class="item">
            <div class="f-text">
              <label>
                <Icon type="ios-lock" :size="20" />确认密码：
              </label>
            </div>
            <div class="f-input">
              <input type="password" v-model="userInfo.passWord" placeholder="确认密码" />
            </div>
            <div class="f-remove" @click="userInfo.passWord=''">
              <Icon type="ios-close-circle" />
            </div>
          </div>
        </div>
        <div style="loging-btn">
          <Button size="large" type="info" @click="login" long>保存</Button>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
export default {
  data() {
    return {
      userInfo: { newpassword: "", passWord: "" }
    };
  },
  methods: {
    login() {
      if (this.userInfo.newpassword == "" || this.userInfo.newpassword.trim() == "")
        return this.$Message.error("请输入新密码");

      if (this.userInfo.passWord == "" || this.userInfo.passWord.trim() == "")
        return this.$Message.error("请输入确认密码");

      this.http
        .post(
          "/api/Sys_User/ModifRest",
          {
            newpassword: this.userInfo.newpassword,
            password: this.userInfo.passWord,
            u:this.$route.query["u"],
            v:this.$route.query["v"]
          },
          "提交中...."
        )
        .then(result => {
          if (!result.status) return this.$Message.error(result.message);
          this.$Message.info("修改成功,正在跳转!");
          //this.$store.commit("setUserInfo", result.data);
          this.$router.push({ path: "/login" });
        });
    }
  }
};
</script>


<style lang="less" scoped>
.tm-bg {
  min-width: 700px;
  background-color: #5280e0;
 // background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='100%25' height='100%25' viewBox='0 0 800 400'%3E%3Cdefs%3E%3CradialGradient id='a' cx='396' cy='281' r='514' gradientUnits='userSpaceOnUse'%3E%3Cstop offset='0' stop-color='%233b3b6b'/%3E%3Cstop offset='1' stop-color='%23330000'/%3E%3C/radialGradient%3E%3ClinearGradient id='b' gradientUnits='userSpaceOnUse' x1='400' y1='148' x2='400' y2='333'%3E%3Cstop offset='0' stop-color='%23146cc9' stop-opacity='0'/%3E%3Cstop offset='1' stop-color='%23146cc9' stop-opacity='0.5'/%3E%3C/linearGradient%3E%3C/defs%3E%3Crect fill='url(%23a)' width='800' height='400'/%3E%3Cg fill-opacity='0.5'%3E%3Ccircle fill='url(%23b)' cx='267.5' cy='61' r='300'/%3E%3Ccircle fill='url(%23b)' cx='532.5' cy='61' r='300'/%3E%3Ccircle fill='url(%23b)' cx='400' cy='30' r='300'/%3E%3C/g%3E%3C/svg%3E");
  background-attachment: fixed;
  background-size: cover;
}
.f-remove {
  display: none;
  cursor: pointer;
}

// .log-bg {
//   width: 100%;
//   height: 100%;
//   background-image: url(xxxxx.jpg);
//   background-repeat: no-repeat;
//   background-size: 100% 100%;
//   -moz-background-size: 100% 100%;
// }
.form-user {
  margin: 40px 0;
  .item:hover .f-remove {
    display: block;
  }
  .item {
    display: flex;
    padding-bottom: 5px;
    border-bottom: 1px solid #eee;
    margin-bottom: 30px;
    display: flex;
    .f-text {
      color: #868484;
      font-weight: 400;
      width: 120px;
      font-size: 16px;
      i {
        position: relative;
        top: -2px;
        right: 5px;
      }
    }
    .f-input {
      border: 0px;
      flex: 1;
      input {
        padding-left: 15px;
        font-size: 16px;
        font-weight: 400;
        color: #807f7f;
        width: 100%;
        outline: none;
        border: none;
      }
    }
    input:focus {
      outline: none;
      background-color: transparent;
    }
    input::selection {
      background: transparent;
    }
    input::-moz-selection {
      background: transparent;
    }
  }
}
input:-webkit-autofill {
  box-shadow: 0 0 0px 1000px white inset;
}
.login-contianer {
  transform: translateY(-50%);
  top: 50%;
  position: absolute;
  margin: 0 auto;
  left: 0;
  width: 500px;
  height: 560px;
  right: 0;
  text-align: center;
  .login-form {
    margin-top: 25px;
    border-radius: 5px;
    padding: 10px 30px 20px 30px;
    right: 0;
    left: 0;
    margin: 0 auto;
    position: absolute;
    width: 400px;
    min-height: 340px;
    background: white;
    box-shadow: 0px 4px 21px #d6d6d6;
  }
}
.login-project {
  line-height: 70px;
  img {
    height: 80px;
  }
  .project-name {
    font-size: 50px;
    position: relative;
    color: white;
    font-weight: 600;
    margin-left: 9px;
  }
  .desc {
    color: wheat;
    font-size: 15px;
  }
}
.loging-btn {
  margin-top: 40px;
}
.action {
  text-align: right;
  margin-top: 20px;
  a {
    margin-left: 20px;
  }
}
.login-footer {
  padding: 10px;
  background: #4c4b4b;
  text-align: center;
  font-size: 16px;
  position: absolute;
  /* margin-bottom: 0px; */
  /* margin-top: 20px; */
  width: 100%;
  bottom: 0px;
  border-top: 1px solid #969393;
  i {
    position: relative;
    top: -2px;
    margin-right: 5px;
  }
  a {
    margin-left: 30px;
    color: #f9ebd0;
  }
}
</style>
<style scoped>
.login-contianer >>> .ivu-form .ivu-form-item-content {
  margin-left: 0px !important;
}
</style>
<style>
input:-webkit-autofill,
input:-webkit-autofill:hover,
input:-webkit-autofill:focus {
  -webkit-box-shadow: 0 0 0px 1000px white inset !important;
  box-shadow: 0 0 0 60px #eee inset;
  -webkit-text-fill-color: #878787;
}
</style>


