import AsyncLoading from "@/components/basic/AsyncLoading.vue";
let extension = {
  components: { //动态扩充组件或组件路径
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
    modelBody: () => ({
      component: import("@/extension/appmanager/bible/Bible_Sponsor_Topic/SponsorTopicModelBody.vue"),
      loading: AsyncLoading
    }),
    modelFooter: ''
  },
  text: "", //只能看到当前角色下的所有帐号
  buttons: [], //扩展的按钮
  methods: {
    //事件扩展
    onInit() {

      //缓存当前table页面，点击左边树形菜单时，直接刷新此页面
      this.$store.getters.data().viewGridDemo = this;
      //初始化预览与弹出框大小
      //根据用户权限初始化按钮
      this.initButton();
      //将当前vue对象写入vuex来操作kindeditor
      //或者使用 this.$emit("parentCall", $vue => {})在子组件中操作父组件
      this.$store.getters.data().editor = this;
      //设置保存成功后，不关闭弹出框,保存后关闭
      //this.boxOptions.saveClose = false;
      //设置查询表格只能单选
      //this.single = true;

      //手动设置弹出框高与宽度
      this.boxOptions.height = document.documentElement.clientHeight * 0.8
      this.boxOptions.width = document.documentElement.clientWidth * 0.8;

      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          //跟指定的编辑字段加事件
          if (item.field == 'Url') {
            item.fileTypes = ["jpg", "jpeg", "png", "bmp", "gif", "webp", "ico"];
            // item.autoUpload = false;
            item.img = true;
            item.video = false;
            // item.fileTypes = ['mp4', 'mkv']
            item.uploadBefore = (files) => {
              //上传七牛
              this.dataapi.uploader(files, this.editFormFileds, item.field, "img");
              return false;
            }
          }
          //跟指定的编辑字段加事件
          // if (item.field == 'Url') {
          //   item.fileTypes = ["jpg", "jpeg", "png", "bmp", "gif", "webp", "ico"];
          //   // item.autoUpload = false;
          //   item.uploadBefore = (files) => {
          //     //上传七牛
          //     this.dataapi.uploader(files, this.editFormFileds, item.field, "img");
          //     return false;
          //   }
          // }
          //跟指定的编辑字段加事件
          if (item.field == 'VideoUrl') {
            item.autoUpload = true;
            item.isQiniu = true;
            item.video = true;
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
            item.video = false;
            //item.video = true;
            item.uploadBefore = (files) => {
              //上传七牛
              this.dataapi.uploader(files, this.editFormFileds, item.field, "video");
              return false;
            }
          }
          //已经在上文件组件中处理,这里可以不处理了
          // this.columns.forEach(item => {
          //   //设置url点击事件
          //   if (item.field == 'Url') {
          //     // item.title = "页面预览";
          //     item.formatter = (row) => { return '<a>预览</a>' }
          //     item.click = (row, column, event) => {
          //       this.preview(row);
          //     }
          //   }
          // });

        })
      })

    },
    //事件扩展 Bible_Sponsor_Record
    initButton() {
      //当前用户是否有编辑或新建权限
      //或者读取当前用户的按钮权限:
      //1、 this.permission.getButtons('App_News')//App_News为菜单配置的url表名
      //或者2、 this.$store.state.system.permission获取用户的所有权限信息
      if (this.currentReadonly) {
        return;
      }
      // this.buttons.splice(2, 0, {
      //     name: "设置封面", icon: 'md-create', value: 'Edit', type: 'info',
      //     onClick: function () { this.setCover(); }
      // })
      //设置表的最大高度
      //this.tableMaxHeight = 400;
      //table内容超出后自动换行
      this.textInline = false;

      //添加弹出框生成静态页面的按钮
      this.boxButtons.splice(0, 0, ...[{
          name: "生成静态页面",
          icon: 'ios-cart',
          type: 'info',
          onClick: function() {
            this.publish();
          }
        },
        {
          name: "预览页面",
          icon: 'ios-globe',
          type: 'info',
          onClick: function() {
            if (!this.currentRow || !this.currentRow.Content || !this.currentRow.DetailUrl) {
              return this.$Message.error("请先【保存】,再点击【生成静态页面】")
            }
            this.preview(this.currentRow);
          }
        }
      ])
    },

    modelOpenAfter(row) {

    }, //点击编辑/新建按钮弹出框后，可以在此处写逻辑，如，从后台获取数据
    // addBefore(formData) { //新建前验证
    //   return this.validContent(formData);
    // },
    // updateBefore(formData) { //修改前验证
    //   return this.validContent(formData);
    // },
    addBefore(formData) { //新建或编辑功能点保存时可以将从表1，从表2的数据提到后台
      debugger
      // this.setFormData(formData);
      this.validContent(formData);
      this.publish();
      return true;
    },
    updateBefore(formData) { //编辑时功能点保存时可以将从表1，从表2的数据提到后台
      debugger
      // this.setFormData(formData);
      this.validContent(formData);
      this.publish();
      return true;
    },
    validContent(formData) {
      if (!this.currentRow.Content) {
        this.$Message.error("请编辑要发布的内容");
        return false;
      }
      formData.mainData.Content = this.currentRow.Content;
      return true;
    },
    onInited() {
      // this.height = this.height - 95;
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
    preview(row) { //预览html页面
      if (!row.DetailUrl || row.DetailUrl.indexOf('.html') == -1 || !this.base.isUrl(this.http.ipAddress + row.DetailUrl)) {
        return this.$Message.error("请先发布静态页面")
      }
      var token = JSON.parse(window.localStorage.getItem("user")).token;
      window.open(this.http.ipAddress + row.DetailUrl + "?token=" + token +"&type=1");
    },
    publish() { //生成静态页面
      if (!this.currentRow || !this.currentRow[this.table.key]) {
        return this.$Message.error("请先保存数据")
      }
      if (!this.currentRow.Content) {
        return this.$Message.error("请编辑要发布的内容")
      }
      this.http.post("api/Bible_Topic/createPage", this.currentRow).then(x => {
        if (x.status) {
          // this.editFormFileds.DetailUrl = x.data.url;
          this.currentRow.DetailUrl = x.data.url;
        }
        this.refresh();
        return this.$Message.info(x.message)
      })
    },
    // setCover() {  //设置封面图片
    //     let rows = this.getSelectRows();
    //     if (rows.length == 0) {
    //         return this.$Message.error("请选中要设置封面的行")
    //     }
    //     this.$refs.gridHeader.fileInfo = this.getFilePath(rows[0].ImageUrl) || [];
    //     this.$refs.gridHeader.model = true;
    // },
    getFilePath(pathSring) { //拆分url并初始化图片到上传组件中
      //获取表的图片与文件显示
      if (!pathSring) return "";
      let fileInfo = [],
        filePath = pathSring.replace(/\\/g, "/").split(",");
      for (let index = 0; index < filePath.length; index++) {
        let file = filePath[index];
        if (file.indexOf(".") == -1) {
          continue;
        }
        let splitFile = file.split("/");
        if (splitFile.length == 0) {
          continue;
        }
        fileInfo.push({
          name: splitFile[splitFile.length - 1],
          path: this.base.isUrl(file) ? file : this.http.ipAddress + file
        });
      }
      return fileInfo;
    }
  }
};
export default extension;
