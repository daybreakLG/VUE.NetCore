//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
let extension = {
    components: {//动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader:'',//{ template: "<div>扩展组xx件</div>" },
        gridBody: '',
        gridFooter: '',
        //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
        modelHeader: '',
        modelBody: '',
        modelFooter: ''
    },
    buttons: {view: [], box:[],  detail:[]},//扩展的按钮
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
        onInit() {

            let videourl = this.getOption("VideoUrl");
            var audiourl = this.getFormOption('AudioUrl');
           // let classifitype = this.getOption("Type");
           // var selection = this.getFormOption('Type');

            let type = this.$route.params.Type;
            //this.$refs
            //var d=this.$refs.table1.delRow();
            //处理编辑数据 
            this.editFormOptions.forEach(x => {
                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    if (item.field == 'VideoUrl') {
                        item.type = 'file';//可以指定上传文件类型img/file/excel
                        //设置上传图片字段100%宽度
                        item.colSize = 12;
                        //启用多图上传(默认单图)
                        item.multiple = true;
                        //禁止自动上传(默认自动上传)
                        item.autoUpload=false;
                        //最多可以上传3张照片
                        item.maxFile = 3;
                        //限制图片大小，默认3M
                        item.maxSize = 3;
                        //选择文件时
                        item.onChange=(files)=>{
                           console.log('选择文件事件')
                           //此处不返回true，会中断代码执行
                           return true;
                        }
                        //上传前
                        item.uploadBefore=(files)=>{
                          console.log('上传前')
                          return true;
                        }
                         //上传后
                         item.uploadAfter=(files)=>{
                          console.log('上传后')
                          return true;
                        }
                      }
                    

                })
            })
        },
        resetAddFormBefore() { //重置新建表单前的内容
            var selection = this.getFormOption('Type');
            this.editFormFields[selection.field] = this.$route.params.Type;
            return true;
        },
        // addAfter(result) {//新建保存后result返回的状态及表单对象
        //     //this.$Notice.success({ title: this.detailOptions.cnName + '新建完成后：', desc: '返回的数据' + JSON.stringify(result) });
        //     return true;
        // },
        addBefore(formData) { //新建保存前formData为对象，包括明细表
            //formData格式：
            // {
            //     mainData: { 主表字段1: 'x1', 主表字段2: 'x2' },
            //     detailData: [{ 明细表字段1: d1 }],
            //     delKeys: null //删除明细表行数据的id
            // }

            formData.mainData.Type= this.$route.params.Type;;//还可以继续手动添加值
            //var selection = this.getFormOption('Type');
            //this.editFormFields[selection.field] = this.$route.params.Type;
            //this.editFormFileds[selection.field]=this.$route.params.Type;
            //如果需要同时提交其他数据到后台，请设置formData.extra=xxxx
            //后台在表xxxxService.cs中重写Add方法即可从saveDataModel参数中拿到extra提交的对象
            //this.$Notice.success({ title: this.detailOptions.cnName + '新建前：', desc: '提前的数据：' + JSON.stringify(formData) });
            return true;
        },
        searchBefore(param) {
            //查询ViewGird表数据前,param查询参数
            // param.wheres.push({
            //     name: "SchoolId",
            //     value: this.$route.params.SchoolId
            // }) 
            param.wheres.push({
                name: "Type",
                value: this.$route.params.Type
            });
            return true;
        },
        //封面图片上传完成后，将图片的路径更新到表中
        uploadBefore(result, files) {
           // alert("123")
            // if (!result.status) {
            // return true;
            // }
            // //上传完成后，保存每个图片所存储的文件路径
            // let fileUrls = files.map(x => {
            // return result.data + x.name;
            // });
            // let data = { imageUrl: fileUrls.join(",") };
            // //父组件vue对象
            // let $parentVue;
            // //获取父组件当前选中行的id用于后台更新
            // this.$emit("parentCall", $vue => {
            // $parentVue = $vue;
            // data.Id = $vue.getSelectRows()[0].Id;
            // });
            // this.http.post("api/news/setCover", data, "正在设置图片封面").then(x => {
            // //刷新查询界面table
            // $parentVue.refresh();
            // this.model = false;
            // });
            return true;
        }
    }
};
export default extension;