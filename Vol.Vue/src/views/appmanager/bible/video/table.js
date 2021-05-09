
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
    // pauseUpload() {
    //   this.uploader.stop()
    // },
    // continueUpload() {
    //   this.uploader.start()
    // },
    // initUploader() {
    //   let plupload = window.plupload
    //   let Qiniu = global.Qiniu
    //   let _this = this
    //   // domain为七牛空间对应的域名，选择某个空间后，可通过 空间设置->基本设置->域名设置 查看获取
    //   let isIphone5 = this.phoneType === '5'
    //   // uploader为一个plupload对象，继承了所有plupload的方法
    //   Qiniu.uploader({
    //     runtimes: 'html5,flash,html4', // 上传模式，依次退化
    //     browse_button: 'pickfiles', // 上传选择的点选按钮，必需
    //     uptoken: 'Fns2wy6XA4wLwO4xnkBBUHe0NLAVH7bZ4kzgbCz4:-XYS1jGKwffzChsVI0RKpShLxvE=:eyJzY29wZSI6ImJpYmxlLXNkcmVzLXZpZGVvIiwiZGVhZGxpbmUiOjE2MjA1NzYxOTN9', // uptoken是上传凭证，由其他程序生成
    //     get_new_uptoken: true, // 设置上传文件的时候是否每次都重新获取新的uptoken
    //     //bucket_name: 'common-web', // 空间名    //
    //     bucket_name: 'bible-sdres-video', // 空间名  
    //     unique_names: false, // 默认false，key为文件名。若开启该选项，JS-SDK会为每个文件自动生成key（文件名）
    //     save_key: false, // 默认false。若在服务端生成uptoken的上传策略中指定了sava_key，则开启，SDK在前端将不对key进行任何处理
    //     //domain: 'http://v10.shenduxuetang.com',
    //     domain: 'https://video.beixuanzhijia.com/', // bucket domain eg:http://qiniu-plupload.qiniudn.com/
    //     // container: 'video_container', // 上传区域DOM ID，默认是browser_button的父元素
    //     max_file_size: '100mb', // 最大文件体积限制
    //     dragdrop: false, // 开启可拖曳上传
    //     drop_element: 'video_container', // 拖曳上传区域元素的ID，拖曳文件或文件夹后可触发上传
    //     chunk_size: '4mb', // 分块上传时，每块的体积
    //     max_retries: 3, // 上传失败最大重试次数
    //     auto_start: true, // 选择文件后自动上传，若关闭需要自己绑定事件触发上传
    //     multi_selection: !isIphone5,
    //     init: {
    //       Key: function (up, files) {
    //         _this.filename = files.name;//new Date().getTime() + "/" + 
    //         return _this.filename
    //       },
    //       FilesAdded: function (up, files) {
    //         plupload.each(files, function (file) {
    //           // 文件添加进队列后，处理相关的事情
    //           console.log('FilesAdded')
    //           _this.fileSize = _this.toDecimal(file.size)
    //         })
    //       },
    //       BeforeUpload: function (up, file) {
    //         // console.log('BeforeUpload')
    //         //this.filename= file.name;
    //         this.filename = new Date().getTime() + "/" + file.name;
    //         let params = {
    //           filename: this.filename
    //         }
    //       },
    //       ChunkUploaded: function (up, file, info) {
    //         console.log('ChunkUploaded')
    //       },
    //       UploadProgress: function (up, file) {
    //         // 每个文件上传时，处理相关的事情
    //         _this.filePercent = parseInt(file.percent)
    //         _this.fileLoaded = plupload.formatSize(file.loaded).toUpperCase()
    //         _this.fileSpeed = plupload.formatSize(file.speed).toUpperCase()
    //       },
    //       FileUploaded: function (up, file, info) {
    //         console.log('FileUploaded')
    //         let response = JSON.parse(info.response)
    //         _this.hash = response.hash
    //         _this.resFileName = response.key
    //         _this.coverPic = 'https://video.beixuanzhijia.com/' + response.key;
    //       },
    //       Error: function (up, err, errTip) {
    //         // 上传出错时，处理相关的事情
    //         _this.$toast('Error =')
    //         _this.$toast(err)
    //         _this.$toast('errTip =')
    //         _this.$toast(errTip)
    //       },
    //       UploadComplete: function () {
    //         // 队列文件处理完毕后，处理相关的事情
    //         // _this.$toast('UploadComplete')
    //       }
    //     }
    //   })
    // },
    // getTokenVideo() {
    //   let token = this.$store.getters.getQiniuSdresvideoToken()
    //   if (token == "") {
    //     this.http.get('/api/Qiniu/GetUploadToken?bucket=bible-sdres-video', {}, "")
    //       .then(x => {
    //         if (x.status) {
    //           //this.token = x.data;
    //           this.$store.commit("setQiniuSdresvideoToken", x.data);
    //         }
    //       });
    //   }
    // },
    // getTokenimage() {
    //   let token = this.$store.getters.getQiniuSdresimageToken();
    //   if (token == "") {
    //     this.http.get('/api/Qiniu/GetUploadToken?bucket=bible-sdres-image', {}, "")
    //       .then(x => {
    //         if (x.status) {
    //           //this.token = x.data;
    //           this.$store.commit("setQiniuSdresimageToken", x.data);
    //         }
    //       });
    //   }
    // },
    onInit() {
      //获取七牛token
      //this.dataapi.GetTokenVideo();
      //获取七牛token
      //this.dataapi.GetTokenImage();

      //缓存当前table页面，点击左边树形菜单时，直接刷新此页面
      this.$store.getters.data().viewGridDemo = this;
      // this.boxOptions.height = 800;

      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          //跟指定的编辑字段加事件
          if (item.field == 'VideoUrl') {
            // item.fileTypes = ["avi", "mkv", "mp4", "mov", "flv", "rm,", "rmvb", "swf"];
            item.autoUpload = false;

            item.uploadBefore = (files) => {
              //上传七牛
              this.dataapi.uploader(files, this.editFormFileds, item.field, "video");
              return false;
            }
          }
          if (item.field == 'AudioUrl') {
            item.fileTypes = ["mp3", "wav", "wmv", "rmi", "aac"];
            item.uploadBefore = (files) => {
              //上传七牛
              // this.uploader(files, item.field)
              this.dataapi.uploader(files, this.editFormFileds, item.field, "video");
              return false;
            }
          }
          //已经在上文件组件中处理,这里可以不处理了
          // this.columns.forEach(item => {
          //   //设置url点击事件
          //   if (item.field == 'VideoUrl') {
          //     // item.title = "页面预览";
          //     // item.formatter = (row) => { return '<a>预览</a>' }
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
      this.http.get("/api/Qiniu/GetVideoPlay?url=" + row.VideoUrl, {})
        .then(x => {
          window.open(x.url);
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
