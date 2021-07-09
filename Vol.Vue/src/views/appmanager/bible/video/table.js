
//require('qiniu-js/dist/qiniu.min.js')
//import  qiniu from 'qiniu-js'
//import 'qiniu-js/dist/qiniu.min.js';
import AsyncLoading from "@/components/basic/AsyncLoading.vue";
let extension = {
  components: {//动态扩充组件或组件路径
    //表单header、content、footer对应位置扩充的组件
    gridHeader: '',
    gridBody: '',
    // {
    //   template: `<Alert  type="success" show-icon>
    //     表单高度自定义设置<template slot="desc">
    //     整个页面分为:左边树形菜单Tree.vue与右边Table.vue(代码生成的页面,复制过来即可)两部份,按照此格式配置即可
    //     </template> </Alert>`
    // },
    gridFooter: '',
    //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
    modelHeader: '',
    modelBody: '',
    // modelBody: () => ({ component: import("./App_News/App_NewsModelBody.vue"), loading: AsyncLoading }),
    modelFooter: ''
  },
  text: "",//只能看到当前角色下的所有帐号
  buttons: [],//扩展的按钮
  methods: {//事件扩展
    getOption(field) {
      let option;
      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          if (item.field == field) {
            option = item;
          }
        })
      })
      return option;
    },
    getFormOption(field) {
      let option;
      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          if (item.field == field) {
            option = item;
          }
        })
      })
      return option;
    },
    toDecimal(size) {
      size = size / 1024 / 1024
      var f = parseFloat(size)
      if (isNaN(f)) {
        return
      }
      f = Math.round(size * 10) / 10
      var s = f.toString()
      var rs = s.indexOf('.')
      if (rs < 0) {
        rs = s.length
        s += '.'
      }
      while (s.length <= rs + 1) {
        s += '0'
      }
      return s
    },
    getPhoneType() {
      // 正则,忽略大小写
      var patternPhone = new RegExp('iphone', 'i')
      var patternAndroid = new RegExp('Android', 'i')
      var userAgent = navigator.userAgent.toLowerCase()
      var isAndroid = patternAndroid.test(userAgent)
      var isIphone = patternPhone.test(userAgent)
      var phoneType = 'phoneType'
      if (isAndroid) {
        var zhCnIndex = userAgent.indexOf('-')
        var spaceIndex = userAgent.indexOf('build', zhCnIndex + 4)
        var fullResult = userAgent.substring(zhCnIndex, spaceIndex)
        phoneType = fullResult.split('')[1]
      } else if (isIphone) {
        // 6   w=375    6plus w=414   5s w=320     5 w=320
        var wigth = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth
        if (wigth > 400) {
          phoneType = 'iphone6 plus'
        } else if (wigth > 370) {
          phoneType = 'iphone6'
        } else if (wigth > 315) {
          phoneType = '5'
        } else {
          phoneType = 'iphone 4s'
        }
      } else {
        phoneType = '您的设备太先进了'
      }
      return phoneType;
    },
    onInit() {
      //获取七牛token
      this.dataapi.GetTokenVideo();
      //获取七牛token
      this.dataapi.GetTokenImage();

      //缓存当前table页面，点击左边树形菜单时，直接刷新此页面
      this.$store.getters.data().viewGridDemo = this;
      // this.boxOptions.height = 800;

      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          //跟指定的编辑字段加事件
          if (item.field == 'VideoUrl') {
            item.autoUpload = false;
            item.isQiniu = true;
          //  item.fileTypes = ['mp4', 'm2v', 'mkv']
            item.fileTypes = ['mp4', 'mkv']
            item.uploadBefore = (files) => {
              //上传七牛
              this.dataapi.uploader(files, this.editFormFileds, item.field, "video");
              return false;
            } 
            item.click = (row, column, event) => {
              this.preview(row);
            }
          }
          if (item.field == 'AudioUrl') {
            item.fileTypes = ["mp3", "wav"];
            item.isQiniu = true;
            item.uploadBefore = (files) => {
              //上传七牛
              this.dataapi.uploader(files, this.editFormFileds, item.field, "video");
              return false;
            }
          }
          // //已经在上文件组件中处理,这里可以不处理了
          // this.columns.forEach(item => {
          //   //设置url点击事件
          //   if (item.field == 'VideoUrl') {
          //    // item.title = "页面预览";
          //     item.formatter = (row) => { return '<div style="cursor:pointer;' +
          //     'background:#f815a8;color:white;' +
          //     'width:81px;text-align:center;border-radius:4px;">' +
          //     '结算</div>' }
          //     item.click = (row, column, event) => {
          //       this.preview(row);
          //     }
          //   }
          // });

        })
      })
    },
    onInited() {
      // this.height = this.height - 95;
    },
    preview(row) { //预览html页面
      // if (!row.VideoUrl ) {
      //     return this.$Message.error("请先发布静态页面")
      // }
      // debugger
      this.http.get("/api/Qiniu/GetVideoPlay?url=" + row.VideoUrl, {})
        .then(x => {
          window.open(x.data);
        });
    },
    searchBefore(param) {
      //点击左边tree时加载table数据，其他情况都不加载数据
      let treeId = this.$store.getters.data().treeDemo1.treeId;
      if (treeId === undefined) {
        return false;
      }
      //将查询的treeid(角色id)提交到后台
      param.value = treeId;
      //生成查询条件
      // param.wheres = [{ name: 'Role_Id', value: treeId }]
      return true;
    },
    addBefore(param) { //保存前
      let treeId = this.$store.getters.data().treeDemo1.treeId;
      if (treeId === undefined) {
        this.$Message.error("请选择左侧类别")
        return false;
      }
      //添加默认新建的值到后台
      //新建用户的角色默认为当前树形菜单选中的角色
      param.mainData.Role_Id = treeId;
      param.mainData.IsRegregisterPhone = 0;
      return true;
    },
    addAfter(result) {//用户新建后，显示随机生成的密码
      if (!result.status) {
        return true;
      }
      return true;
    },
    modelOpenAfter() {
      //点击弹出框后，如果是编辑状态，禁止编辑用户名，如果新建状态，将用户名字段设置为可编辑
      let isEDIT = this.currentAction == this.const.EDIT;
      this.editFormOptions.forEach(item => {
        item.forEach(x => {
          if (x.field == "UserName") {
            this.$set(x, "disabled", isEDIT)
          }
        })
        //不是新建，性别默认值设置为男
        if (!isEDIT) {
          this.editFormFileds.Gender = "0";
        }
      })
    }
  }
};
export default extension;
