<template>
  <div class="m-detail">
    <!-- <div class="m-title">
      <h2>合同详情</h2>
    </div> -->
    <div class="m-tabs">
      <Tabs>
        <TabPane label="合同明细" icon="md-apps">
          <!-- <div style="margin-bottom:10px;text-align: right;">
            <Button type="info" ghost @click="clear">清空表</Button>
            <Button type="info" ghost @click="del">删除行</Button>
            <Button type="info" ghost @click="add">添加行</Button>
            <Button type="info" ghost @click="getRows">获取选中的行</Button>
          </div> -->
          <vol-table
            ref="table"
            :linkView="_linkView"
            :columns="columns" 
            :height="200"
            :index="true"  
            :tableData="tableData"
            @loadBefore="loadBefore"
            :defaultLoadPage="false"
            :pagination-hide="true"
            :loadKey="true"
          ></vol-table>
        </TabPane>
      </Tabs>
    </div> 
  </div>
</template>
<script>
import VolForm from "@/components/basic/VolForm.vue";
import VolTable from "@/components/basic/VolTable.vue";
import VolBox from "@/components/basic/VolBox.vue";
export default {
  components: {
    VolForm,
    VolTable,
    VolBox
  },
  data() {
    return {
      row: {},
      loadKey: true, //如果有下拉框的表单，这里设置为true,自动绑定下拉框数据
      formFileds: {
        Variety: "",
        AgeRange: "",
        DateRange: [],
        City: "",
        AvgPrice: 8.88,
        Date: ""
      },  
     
      tableData:[],
      columns:  [{field:'SideBy',title:'签订方',type:'int',bind:{ key:'signedtype',data:[]},width:120,align:'left',sortable:true},
                       {field:'SignatoryBy',title:'签署方名称',type:'string',width:120,align:'left'},
                       {field:'Payment',title:'付款方',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'LiaisonMain',title:'联系人',type:'string',width:120,align:'left'},
                       {field:'Mobile',title:'联系电话',type:'string',width:120,align:'left'},
                       {field:'Address',title:'地址',type:'string',width:120,align:'left'},
                       {field:'BankAccount',title:'银行账户',type:'bigint',width:120,align:'left'},
                       {field:'OpeningBank',title:'开户行',type:'string',width:120,align:'left'},
                       {field:'SignatureUrl',title:'签名',type:'img',width:120,align:'left'}, 
                       {field:'FaceUrl',title:'人脸',type:'img',width:120,align:'left'}, 
                       {field:'FingerprintUrl',title:'指纹',type:'img',width:120,align:'left'}, 
                       {field:'PayerId',title:'付款人ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'Payer',title:'付款人',type:'string',width:120,lign:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'SignatureStatus',title:'签订状态',type:'int',bind:{ key:'signed',data:[]},width:120,align:'left'},
                       {field:'Made_Id',title:'Made_Id',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Contract_Id',title:'Contract_Id',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'SignatoryDate',title:'签署时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'SignatoryID',title:'甲方ID',type:'int',width:120,hidden:true,align:'left'}]
    };
  },
  methods: { 
    rowChangeLoadData(row) {
      //选中行后触发扩展tabs的方法，可以在此处加载tabs里的数据
      // this.http.post("/xxx",{},'正在加载数据').then(x=>{
      // })
      if (this.$refs.table) {
        this.row = row; //保存当前触发的行数据，下面查询时用
        this.tableData=row.Contract_SignedDetails ;
        //触发table查询
       //  this.$refs.table.load(null, true);
         //this.$refs.table.tableData =row.Contract_SignedDetails ;
      }
      // url="/api/Contract_SignedDetails/getPageData"
      console.log("选中行触发tabs方法：" + JSON.stringify(row));
    },
    loadBefore(param, callBack) {
      //单选时触发查询前方法
      //查询前设置查询条件及分页信息
      //根据当前字段查询
      param.wheres = [{ name: "Contract_Id", value: this.row.Contract_Id }];
      callBack(true);
    },
    _linkView(row, column) {
      this.text =
        "点击单元格的弹出框，当前点击的行数据：" + JSON.stringify(row);
      this.viewModel = true;
      //  this.$message.error(JSON.stringify(row));
    },
    del() {
      let rows = this.$refs.table.getSelected();
      if (rows.length == 0) {
        return this.$message.error("请先选中行");
      }
      this.$refs.table.delRow();
    },
    clear() {
     // this.tableData.splice(0);
    },
    add() {
      this.$refs.table.addRow({});
      //  this.tableData.push({});
    },
    getRows() {
      let rows = this.$refs.table.getSelected();
      if (rows.length == 0) {
        return this.$message.error("请先选中行1");
      }
      this.text = "当前选中的行数据：" + JSON.stringify(rows);
      this.viewModel = true;
    }
  }
};
</script>

<style lang="less" scoped>
.m-detail {
  min-height: 400px;
  margin-top: 20px;
  .m-tabs {
    background: white;
    padding: 0 15px;
  }
  .m-title {
    padding: 0 15px;
    h2 {
      font-weight: 500;
    }
  }
  .m-btn {
    text-align: right;
    padding: 10px 0;
  }
}
</style>