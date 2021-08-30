//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
import ContractMadeGridFooter from "./Contract_Made/Contract_MadeGridFooter.vue";
let extension = {
  components: {//动态扩充组件或组件路径
    //表单header、content、footer对应位置扩充的组件
    gridHeader: '',//{ template: "<div>扩展组xx件</div>" },
    gridBody: '',
    gridFooter: ContractMadeGridFooter,
    //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
    modelHeader: '',
    modelBody: '',
    modelFooter: ''
  },
  buttons: { view: [], box: [], detail: [] },//扩展的按钮
  methods: {//事件扩展
    onInit() {
      this.single = true;//设置只能单选 
      this.selectedlast = true//多选,取最后选中行数据
      //设置表的最大高度
      this.tableMaxHeight = 420;
      
      this.editFormOptions.forEach(x => {
        x.forEach(item => {
          if (item.field == 'Type') {
            item.onChange = (arr) => {
              let date = new Date();
              var outTradeNo = date.getFullYear().toString() + (date.getMonth() + 1).toString() +  date.getDate().toString();//
              this.editFormFileds.MadeNo =(arr ? arr:"" )+ outTradeNo;
            }
          }
        })
      }) 
    },
    onInited() {
      var columnIndex = this.detailOptions.columns.findIndex(x => {
              return x.field == 'Enable'
          })
          //在指定的Enable列后面手动增加一列
      this.detailOptions.columns.splice(columnIndex + 1, 0, {
          field: 'oper',
          title: '操作',
          type: 'text',
          width: 100,
          //返回一个标签
          formatter: (row) => {
              return '<a>选择数据</a>'
          },
          //触发事件,可以在此事件再打开一个弹出框等操作
          click: (row, column, event) => {
              this.$refs.modelBody.open(row);
          }
      })
    },
    setValue(val){ 
      this.editFormFiled.Name=val;
    }, 
    rowDetailed(row){
      //alert (row);
    },
    rowChange(row) {//选中行事件
      console.log('选中行：' + JSON.stringify(row));
      //选中行后，加载扩展组件里tabs的数据
      this.$refs.gridFooter.rowChangeLoadData(row);
    },
    searchBefore(param) {
      return true;
    }
  }
};
export default extension;