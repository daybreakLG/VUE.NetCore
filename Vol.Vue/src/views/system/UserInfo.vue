<template>
  <div class="user-info">
    <div class="left">
      <div>
        <img class="header-img" :src="userInfo.img" :onerror="errorImg" />
        <div class="text">
          <p class="name">
            <span>{{userInfo.UserName}}</span>
          </p>
          <p class="date">
            <span>注册日期：{{userInfo.CreateDate}}</span>
          </p>
          <p>
            <!-- <Button
              style="padding: 3px 16px;"
              @click="modifyImg"
              type="info"
              size="small"
              ghost
            >修改头像</Button>-->
            <!-- <VolUpload
              :fileList="false"
              :img="true"
              :maxFile="1"
              :maxSize="3"
              :url="url"
              :upload-before="uploadBefore"
              :upload-after="uploadAfter"
              :on-change="onChange"
            ></VolUpload> -->
          </p>
        </div>
      </div>
      <!-- <Divider>
        <span icon="ios-settings">信息绑定</span>
      </Divider> -->
      <Card class="binding-group" shadow>
        <CellGroup>
          <!-- <Cell :title="'手机：'+(userInfo.phoneNo||'未绑定')">
            <Button
              type="success"
              size="small"
              @click="modifyPhone"
              icon="md-phone-portrait"
              slot="extra"
            >修改手机</Button>
          </Cell>-->
          <!-- <Cell :title="'邮箱：'+(userInfo.Email||'未绑定')">
            <Button
              type="info"
              size="small"
              @click="modifyEmail"
              icon="ios-mail-outline"
              slot="extra"
            >绑定邮箱</Button>
          </Cell> -->
        </CellGroup>
      </Card>
      <div style="padding: 17px;">
        <Button type="error" @click="modifyPwd" size="large" icon="md-lock" long>修改密码</Button>
      </div>
    </div>
    <div class="right">
      <vol-form ref="form" :load-key="true" :width="500" :formRules="editFormOptions" :formFileds="editFormFileds">
        <div slot="header">
          <Divider>
            <span class="ivu-icon ios-alert-outline">个人信息</span>
          </Divider>
        </div>
        <div slot="footer">
          <Button
            style="margin-top: 2px;"
            type="info"
            size="large"
            icon="md-checkmark-circle"
            long
            @click="modifyInfo"
          >保存</Button>
        </div>
      </vol-form>
    </div>
    <VolBox
      :width="500"
      :height="260"
      :footer="false"
      :model.sync="modifyOptions.model"
      title="修改密码"
    >
      <div style="padding:10px;20px;">
        <VolForm ref="pwd"  :formRules="modifyOptions.data" :formFileds="modifyOptions.fileds"></VolForm>
        <Button type="info" size="large" icon="md-checkmark-circle" long @click="savePwd">保存</Button>
      </div>
      <div slot="footer">
        <span></span>
      </div>
    </VolBox>
  </div>
</template>
<script>
import VolForm from "@/components/basic/VolForm.vue";
// import VolUpload from "@/components/basic/VolUpload.vue";
export default {
  components: {
    VolForm: VolForm,
    // VolUpload,
    VolBox: () => import("@/components/basic/VolBox.vue"),
  },
  methods: {
    uploadBefore(files) {
      console.log("上传前的文件:" + this.getFileNames(files));
      return true;
    },
    uploadAfter(result, files) {
      console.log(
        "上传结果" +
          JSON.stringify(result) +
          "上传前的文件:" +
          this.getFileNames(files)
      );
      let img = result.data; // + this.getFileNames(files);
      this.userInfo.HeadImageUrl = img;
      this.userInfo.img =img; //this.base.getImgSrc(img, this.http.ipAddress);
      return true;
    },
    onChange(files) {
      console.log("选择的文件:" + +this.getFileNames(files));
      return true;
    },
    getFileNames(files) {
      let arr = [];
      for (let index = 0; index < files.length; index++) {
        const element = files[index];
        arr.push(element.name);
      }
      return arr.join(",");
    },
    modifyEmail() {
      // this.$message.info("修改邮箱");
      // if (!this.$refs.Email.validate()) return;
      // let url =  "/api/Sys_User/modifyPwd?Email=" +
      // this.modifyOptions.fileds.Email;
      // this.http.post(url, {}, true).then(x => {
      //   if (!x.status) {
      //     return this.$message.error(x.message);
      //   }
      //   this.modifyOptions.model = false;
      //   this.$Message.success(x.message);
      //   this.$refs.pwd.reset();
      // });
    },
    modifyPhone() {
      this.$message.info("修改电话");
    },
    modifyPwd() {
      this.$refs.pwd.reset();
      this.modifyOptions.model = true;
    },
    savePwd() {
      if (!this.$refs.pwd.validate()) return;
      if (
        this.modifyOptions.fileds.newPwd != this.modifyOptions.fileds.newPwd1
      ) {
        return this.$message.error("两次密码不一致");
      }
      let url =
        "/api/Sys_User/modifyPwd?oldPwd=" +
        this.modifyOptions.fileds.oldPwd +
        "&newPwd=" +
        this.modifyOptions.fileds.newPwd;
      this.http.post(url, {}, true).then((x) => {
        if (!x.status) {
          return this.$message.error(x.message);
        }
        this.modifyOptions.model = false;
        this.$Message.success(x.message);
        this.$refs.pwd.reset();
      });
    },
    modifyInfo() {
        this.userInfo.UserName=this.editFormFileds.userName; 
        this.userInfo.UserTrueName = this.editFormFileds.userTrueName;
        this.userInfo.PhoneNo = this.editFormFileds.phoneNo; 
        this.userInfo.Gender = this.editFormFileds.gender;
        this.userInfo.RoleName = this.editFormFileds.roleName;
        this.userInfo.UserTrueName=this.editFormFileds.userTrueName; 
        this.userInfo.Enable = 1;
        //this.userInfo.HeadImageUrl=this.userInfo.img;
        let formData = {
          mainData: this.userInfo,
          detailData: null,
          delKeys: null
        };
 
        this.http.post("/api/Sys_User/update", formData, true).then(x => {
          if (!x.status) {
            this.$Message.error(x.message);
          }else  {
            this.$Message.success(x.message);
          }
        });
     
    }
  },
  created() {
    this.http.post("/api/Sys_User/getCurrentUserInfo", {}, true).then((x) => {
      if (!x.status) {
        return this.$message(x.message);
      }
      x.data.createDate = (x.data.createDate || "").replace("T", " ");
      //x.data.gender = x.data.gender + "";
      this.$refs.form.reset(x.data);
      this.userInfo.img =x.data.headImageUrl;// this.base.getImgSrc(x.data.headImageUrl,this.http.ipAddress);
      //let d = this.base.getImgSrc(x.data.headImageUrl, this.http.ipAddress);
     // this.userImg = this.base.getImgSrc(userInfo.img, this.http.ipAddress);

      this.userInfo.CreateDate = x.data.createDate;
      this.userInfo.UserName = x.data.userTrueName;
      this.userInfo.PhoneNo = x.data.phoneNo;
      this.userInfo.Email = x.data.email;
      this.userInfo.Gender = x.data.gender;
      this.userInfo.RoleName = x.data.roleName;
      this.userInfo.UserTrueName=x.data.userTrueName; 
      this.userInfo.Enable=x.data.Enable;
      this.userInfo.User_Id= x.data.user_Id;
      this.userInfo.Role_Id= x.data.role_Id;
      this.userInfo.img= x.data.headImageUrl; 
    });
  },
  data() {
    return {
      url: "/api/Sys_User/Upload",
      errorImg: 'this.src="' + require("@/assets/imgs/error-img.png") + '"',
      modifyOptions: {
        model: false,
        fileds: { oldPwd: "", newPwd: "", newPwd1: "" },
        data: [
          [
            {
              columnType: "string",
              required: true,
              title: "旧密码",
              field: "oldPwd",
            },
          ],
          [
            {
              type: "password",
              required: true,
              title: "新密码",
              field: "newPwd",
            },
          ],
          [
            {
              type: "password",
              required: true,
              title: "确认密码",
              field: "newPwd1",
            },
          ],
        ],
      },
      binging: [{}],
      userInfo: {
        UserId:"",
        HeadImageUrl: "",
        CreateDate: "--",
        UserName: "--",
        Email: "",
        PhoneNo: "",
       // Gender: "",
        Remark: ""
        // img: "",
        // createDate: "--",
        // userName: "--",
        // email: "",
        // phoneNo: "",
      },
      editFormFileds: {
        RoleName: "",
        UserName: "",
        UserTrueName: "",
        Address: "",
        //Gender: "",
        Remark: "",
        HeadImageUrl: ""
        // roleName: "",
        // userName: "",
        // userTrueName: "",
        // address: "",
        // gender: "",
        // remark: "",
      },
      editFormOptions: [
         [
          {
            columnType: "string",
            title: "用户ID",
            field: "userId",
            disabled: true
          }
        ],
        [
          {
            columnType: "string",
            title: "用户名",
            field: "userName",
            disabled: true,
          },
        ],
       
        [
          {
            columnType: "string",
            title: "角色",
            field: "roleName",
            disabled: true,
            type: "text",
          },
        ],
        [
          {
            columnType: "string",
            title: "真实姓名",
            field: "userTrueName",
            required: true,
            type: "text",
          },
        ],
        [
          {
            columnType: "string",
            title: "地址",
            field: "address",
            type: "text",
          },
        ],
        [
          {
            dataKey: "gender",
            title: "性别",
            field: "gender",
            data: [],
            type: "select",
          }
        ],
        // [
        //   {
        //     columnType: "bool",
        //     dataKey: "gender",
        //     title: "性别",
        //     field: "Gender",
        //     data: {
        //       dicNo: "gender",
        //       data: [
        //         { key: "1", value: "男" },
        //         { key: "0", value: "女" }
        //       ]
        //     },
        //     type: "drop"
        //   }
        // ],
        [
          {
            columnType: "string",
            title: "备注",
            field: "remark",
            colSize: 12,
            type: "textarea",
          },
        ],
      ],
    };
  },
};
</script>
<style scoped>
.binding-group {
  width: 100%;
  padding-bottom: 20px;
}
.binding-group >>> .ivu-cell-link {
  text-align: left;
}
.binding-group >>> .ivu-card-body {
  padding: 0 16px;
}
.binding-group >>> .ivu-cell-title {
  line-height: 24px;
  font-size: 12px;
}
</style>

<style lang="less" scoped>
.upload-img {
  .img-item {
    width: 70px;
    height: 28px;
  }
}
img[src=""],
img:not([src]) {
  opacity: 0;
}
.user-info {
  box-shadow: rgb(214, 214, 214) 0px 4px 21px;
  position: absolute;
  transform: translateY(-40%);
  top: 40%;
  position: relative;
  margin: 0 auto;
  left: 0;
  width: 895px;
  right: 0;
  text-align: center;
  padding: 0px;
  //display: flex;
  .text {
    padding: 5px;
    .name {
      font-weight: bolder;
      font-size: 15px;
      font-weight: 900;
    }
    > p {
      padding-top: 5px;
    }
  }
  .header-img {
    height: 150px;
    width: 150px;
    border-radius: 50%;
    margin-right: 0px;
    top: 4px;
    position: relative;
    border: 3px solid #dfdfdf;
  }
  > div {
    float: left;
    // height: 480px;
    padding-top: 10px;
  }
  .left {
    width: 320px;
    border-right: 1px solid #eee;
    // box-shadow: #d6d6d6 7px 4px 20px;
    // flex: 1;
  }
  .right {
    padding-left: 30px;
    width: 570px;
    // background: #fefefe;
    // flex: 3;
  }
}
</style>


