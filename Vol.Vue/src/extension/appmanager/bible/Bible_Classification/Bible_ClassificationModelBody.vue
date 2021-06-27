<template>
  <div>
  </div>
</template>
<script>
import VolTable from "@/components/basic/VolTable.vue";
import VolHeader from "@/components/basic/VolHeader.vue";
import VolForm from "@/components/basic/VolForm.vue";
import VolBox from "@/components/basic/VolBox.vue";
import VolUpload from "@/components/basic/VolUpload.vue";
export default {
  components: { VolTable, VolBox, VolForm, VolHeader, VolUpload },
  methods: {
    beginEdit(row, column, index) {
      console.log("编辑开始前" + JSON.stringify(row));
      return true;
    },
    endEditBefore(row, column, index) {
      console.log("结束编辑前" + JSON.stringify(row));
      return true;
    },
    endEditAfter(row, column, index) {
      console.log("结束编辑后" + JSON.stringify(row));
      return true;
    },
    del() {
      let rows = this.$refs.table.getSelected();
      if (rows.length == 0) {
        return this.$message.error("请先选中行");
      }
      this.$refs.table.delRow();
    },
    clear() {
      this.tableData.splice(0);
    },
    add() {
      this.tableData.push({});
    },
    getRows() {
      let rows = this.$refs.table.getSelected();
      if (rows.length == 0) {
        return this.$message.error("请先选中行1");
      }
      this.text = "当前选中的行数据：" + JSON.stringify(rows);
      this.viewModel = true;
    },
    cellClick(row) {
      this.text =
        "点击单元格的弹出框，当前点击的行数据：" + JSON.stringify(row);
      this.viewModel = true;
    },
    uploadAfter(result, files) {
      if (!result.status) return true;
      let imgs = [];
      files.forEach((x) => {
        imgs.push(result.data + x.name);
      });
      // //将图片填写表格中
      this.uploadRow.imgs = imgs.join(",");
      //强制刷新表格数据
      let _rows = this.allowTable.data.splice(0);
      this.allowTable.data.push(..._rows);
      this.model = false;
      return true;
    },
  },
  data() {
    return {
      url: "/api/app_news/upload", //使用后台自带的上传文件方法，也可以自定义方法上传
      uploadRow: {},
      fileInfo: [],
      model: false,
      text: "",
      viewModel: false, //点击单元格时弹出框
      tableData: [
        //表数据
        {
          ExpertId: 276,
          ExpertName: "沈万三",
          HeadImageUrl:
            "https://imgs-1256993465.cos.ap-chengdu.myqcloud.com/h5pic/x3.jpg",
          UserName: "13888888881",
          UserTrueName: "孤独比夜还长 ",
          AuditStatus: 0,
          Enable: 1,
          ReallyName: "孤独比夜还长",
          CreateDate: "2018-09-18 17:45:54",
          Creator: 38.88,
        },
        {
          ExpertId: 276,
          ExpertName: "小短腿-鲁班",
          HeadImageUrl:
            "https://imgs-1256993465.cos.ap-chengdu.myqcloud.com/h5pic/x1.jpg",
          UserName: "13888888882",
          UserTrueName: "七秒钟的记忆",
          AuditStatus: 1,
          Enable: 1,
          ReallyName: "七秒钟的记忆1",
          CreateDate: "2018-09-18 17:45:54",
          Creator: 19.2,
        },
        {
          ExpertId: 276,
          ExpertName: "行走在冷风中",
          HeadImageUrl:
            "https://imgs-1256993465.cos.ap-chengdu.myqcloud.com/h5pic/x2.jpg",
          UserName: "13888888883",
          UserTrueName: "不午休的、猫 ",
          AuditStatus: 2,
          Enable: 0,
          ReallyName: "月穿潭底水無痕 ",
          CreateDate: "2018-09-18 17:45:54",
          Creator: 2.2,
        },
      ],
      columns: [
        //表配置
        {
          field: "ExpertId", //数据库表字段,必须和数据库一样，并且大小写一样
          title: "主键ID", //表头显示的名称
          type: "int", //数据类型
          isKey: true, //是否为主键字段
          width: 80, //表格宽度
          hidden: true, //是否显示
          readonly: true, //是否只读(功能未启用)
          require: true, //是否必填(功能未启用)
          align: "left", //文字显示位置
        },
        {
          field: "ExpertName",
          title: "名称",
          type: "string",
          width: 150,
          require: true,
          align: "left",
          edit: { type: "text" },
          sortable: true,
          extra: {
            icon: "ios-search", //图标
            text: "点击事件", //显示文本
            style: "line-height: 31px;margin-left: 3px;", //自定义样式
            //column列配置, row数据, tableData整个table的数据源
            click: (column, row, tableData) => {
              //  this.getRows();
              this.$Message.error("点击标签触发的事件");
            },
          },
        },
        {
          field: "HeadImageUrl",
          title: "头像",
          type: "img",
          width: 160,
          align: "left",
        },
        {
          field: "UserName",
          title: "申请人帐号",
          type: "string",
          //  link: true, //设置link=true后此单元格可以点击获取当前行的数据进行其他操作
          width: 120,
          require: true,
          //    hidden: true, //是否显示
          edit: { type: "text", min: 3, max: 5 },
          align: "left",
        },
        {
          field: "UserTrueName",
          title: "申请人",
          type: "string",
          width: 120,
          align: "left",
          require: true,
          // edit: { type: "text", min: 4, max: 7 },
          click: (row, column) => {
            //单元格点击事亻
            this.$message.error("此单元格没有设置为可以编辑");
          },
          formatter: (row) => {
            //对单元格的数据格式化处理
            return row.UserTrueName;
          },
        },
        {
          field: "AuditStatus",
          title: "审核状态",
          type: "int",
          bind: {
            //如果后面返回的数据为数据源的数据，请配置此bind属性，可以从后台字典数据源加载，也只以直接写上
            key: "audit",
            data: [
              { key: "0", value: "审核中" },
              { key: "1", value: "审核通过" },
              { key: "2", value: "审核未通过" },
            ],
          },
          width: 120,
          align: "left",
        },
        {
          field: "Enable",
          title: "是否启用",
          type: "byte",
          bind: { key: "enable", data: [] }, //此处值为data空数据，自行从后台字典数据源加载
          width: 80,
          require: true,
          align: "left",
          edit: { type: "switch" },
        },
        {
          field: "CreateDate",
          title: "创建时间",
          type: "datetime",
          width: 150,
          readonly: true,
          align: "left",
          edit: { type: "datetime" },
          sortable: true,
        },
        {
          field: "ReallyName",
          title: "真实姓名",
          type: "string",
          width: 120,
          edit: { type: "number", min: 10, max: 20 },
        },
        {
          field: "Creator",
          title: "类型:小数",
          type: "string",
          width: 130,
          edit: { type: "decimal", min: 2.2, max: 5.5 },
        },
      ],
      allowTable: {
        data: [
          {
            userName: "拉美西斯",
            imgs:
              "https://imgs-1256993465.cos.ap-chengdu.myqcloud.com/h5pic/x2.jpg",
            enable: 1,
            date: "2020-03-18 17:45:54",
          },
          {
            userName: "梁什么伟",
            imgs:
              "https://imgs-1256993465.cos.ap-chengdu.myqcloud.com/h5pic/x2.jpg",
            enable: 0,
            date: "2020-03-20 12:20:30",
          },
        ],
        columns: [
          {
            field: "userName",
            title: "用户名",
            require: true,
            edit: { type: "text", keep: true },
            width: 150,
          },
          {
            field: "imgs",
            title: "图文介绍",
            type: "img",
            width: 200,
          },
          {
            field: "upload",
            title: "上传头像",
            width: 160,
            formatter: () => {
              return "<div class='img-btn'>选择图片</div>";
            },
            click: (row, column, event) => {
              this.uploadRow = row; //记录当前上传图片的行
              //清空上传组件的默认图片
              this.fileInfo.splice(0);
              //如果当前的row行有图片，直接将图片添加上传组件中
              if (row.imgs) {
                let _imgs = row.imgs.split(",");
                for (let i = 0; i < _imgs.length; i++) {
                  this.fileInfo.push({ path: _imgs[i], name: "11" });
                }
              }
              this.model = true;
            },
          },
          {
            field: "enable",
            title: "是否可用",
            require: true,
            width: 130,
            edit: { type: "switch", keep: true },
            bind: {
              //如果后面返回的数据为数据源的数据，请配置此bind属性，可以从后台字典数据源加载，也只以直接写上
              key: "audit",
              data: [
                { key: 0, value: "否" },
                { key: 1, value: "是" },
              ],
            },
            onChange: (row, column, data, value) => {
              this.$Message.info(value ? "是" : "否");
            },
          },
          {
            field: "date",
            title: "日期",
            edit: { type: "datetime", keep: true },
            width: 150,
          },
          {
            field: "save",
            title: "操作",
            width: 150,
            formatter: () => {
              return "<div  class='oper-btn'>保存</div>";
            },
            click: (row, column, event) => {
              this.$Message.info("当前保存的行数据：" + JSON.stringify(row));
            },
          },
        ],
      },
      /////////////////////////button编辑配置///////////////////
      eidtWithButton: {
        data: [
          {
            test1: "123",
            test2: "1",
            test3: "789",
            test4: "2018-09-18 17:45:54",
            test5: "123",
          },
          {
            test1: "123x",
            test2: "0",
            test3: "789x",
            test4: "2020-01-18 13:24:26",
            test5: "123x",
          },
        ],
        columns: [
          {
            field: "test1",
            title: "测试1",
            require: true,
            edit: { type: "text", min: 5, max: 7 },
            extra: {
              icon: "ios-search",
              text: "点击可触发事件",
              style: "line-height: 31px;margin-left: 11px;",
              click: (column, row, tableData) => {
                //  this.getRows();
                this.$Message.error("点击标签触发的事件");
              },
            },
            width: 250,
          },
          {
            field: "test2",
            title: "测试2",
            require: true,
            edit: { type: "select" },
            onChange: (column, row, tableData) => {
              this.$Message.error(row["test2"]);
            },
            bind: {
              //如果后面返回的数据为数据源的数据，请配置此bind属性，可以从后台字典数据源加载，也只以直接写上
              key: "audit",
              data: [
                { key: "0", value: "否" },
                { key: "1", value: "是" },
              ],
            },
            width: 130,
          },
          {
            field: "test3",
            title: "测试3",
            width: 160,
          },
          {
            field: "test4",
            title: "测试4",
            edit: { type: "datetime" },
            width: 250,
          },
          {
            field: "test5",
            title: "测试5",
            width: 150,
          },
        ],
      },
    };
  },
};
</script>
<style lang="less" scoped>
.tb {
  padding: 0px 20px;
  margin-top: 20px;
}
.v-header {
  background: white;
  padding: 10px;
}
</style>
<style scoped>
.keep-edit >>> .oper-btn,
.keep-edit >>> .img-btn {
  width: 75px;
  border-radius: 4px;
  padding: 2px 15px;
  background: #eee;
  color: #fff;
  background-color: #03a9f4;
  border-color: #19be6b;
  text-align: center;
  font-size: 12px;
  line-height: 24px;
  cursor: pointer;
}
.keep-edit >>> .oper-btn {
  background-color: #19be6b;
}
</style>