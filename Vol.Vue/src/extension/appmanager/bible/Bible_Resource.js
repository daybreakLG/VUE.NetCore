//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
let extension = {
    components: {//动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader: '',//{ template: "<div>扩展组xx件</div>" },
        gridBody: '',
        gridFooter: '',
        //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
        modelHeader: '',
        modelBody: '',
        modelFooter: ''
    },
    buttons: { view: [], box: [], detail: [] },//扩展的按钮
    methods: {//事件扩展
        onInit() {
            if (this.$route.params.ResourseType == 5) {
                this.table.cnName = "提问管理";
            }
           
        },
        loadBefore: (param, callBack) => {
          //  param.wheres = [{ name: "ResourseType", value: "1234567890" }];
           // callBack(true);
        },
        searchBefore(param) {
            //查询ViewGird表数据前,param查询参数
            // param.wheres.push({
            //     name: "SchoolId",
            //     value: this.$route.params.SchoolId
            // }) 
            param.wheres.push({
                name: "ResourseType",
                value: this.$route.params.ResourseType
            });
            param.value=this.$route.params.ResourseType;
            return true;
        }
    }
};
export default extension;