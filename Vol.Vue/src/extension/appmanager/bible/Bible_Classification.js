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
    //text: "可在代码生成器中设置[是否只读]或如果没有编辑或新建权限，弹出框都是只读的",
    tableAction: "App_News",
    methods: {//事件扩展
        getOption(field) {
            let option;
            var d = this.editFormFields;
            var d = this.editFormFileds;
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

            let classification_type = this.getOption("classification_type");
            var selectOption = this.getFormOption('classification_type');
            let classifitype = this.getOption("Type");
            var selection = this.getFormOption('Type');

            let type = this.$route.params.Type;
            //this.$refs
            var d=this.$refs.table1.delRow();
            //处理编辑数据 
            this.editFormOptions.forEach(x => {
                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    if (item.field == 'ParentId') {
                        item.changeOnSelect = true;
                        let url = "/api/Bible_Classification/getChildTopic" + "?type=" + type;
                        let treedate = [];
                        this.http.get(url, {}, true)
                            .then((result) => {
                                treedate = this.base.convertTree(result.data, (node, data, isRoot) => {
                                    //设定其他字段属性
                                    //node当前遍历的节点：{ name: 'tree1', id: 1, parentId: 0 }
                                    //data整个数据源
                                    //isRoot是否为根节点，一级节点 
                                    //添加一些别的属性 
                                    node.value = node.id;
                                    node.label = node.name;
                                    node.text = node.name;
                                });
                                item.data = treedate;
                            });

                    }

                    if (item.field == 'Type') {
                        this.editFormFields[selection.field] = type;
                        this.editFormFileds[selection.field] = type;
                        // if(type ==1){
                        //     this.editFormFields[item.field]=type;
                        //    // item.data=[];
                        //     //item.data=[{ key: "1", value: "视频" }];
                        // }else{
                        //     //item.data=[{ key: "1", value: "文章" + ~(Math.random() * 100)}];
                        // }

                        //item.value = this.$route.params.Type;
                        // item.text = this.$route.params.Type;
                        // this.editFormFields[item.field] = this.$route.params.Type;
                        // this.editFormFields[item.field] = this.$route.params.Type;
                        // item.onChange = (arr) => {
                        //    // this.editFormFields.ParentId='';
                        //    let parents = this.getOption("ParentId");
                        //    // parents.value ='';
                        //    let type=this.$route.params.Type;
                        //     let url = "/api/Bible_Classification/getChildTopic" + "?type=" + arr;
                        //     this.http.get(url, {}, true)
                        //         .then((result) => {
                        //             let treedate = this.base.convertTree(result.data, (node, data, isRoot) => {
                        //                 //设定其他字段属性
                        //                 //node当前遍历的节点：{ name: 'tree1', id: 1, parentId: 0 }
                        //                 //data整个数据源
                        //                 //isRoot是否为根节点，一级节点 
                        //                 //添加一些别的属性
                        //                 node.value = node.name;
                        //                 node.label = node.name;
                        //                 node.text = node.name;
                        //             });
                        //             parents.data=treedate;

                        //             // if (!result.status) return this.$message.error(result.message);
                        //             // this.data.splice(0);
                        //             // this.data = result.data;
                        //             // this.data.forEach((x) => {
                        //             //   if (x.parentId == 0) {
                        //             //     x.lv = 1;
                        //             //     x.children = [];
                        //             //     this.tree.push(x);
                        //             //     this.getTree(x.id, x);
                        //             //   }
                        //             // });
                        //             // this.openKeys.push(this.tree[0].id);
                        //             // this.selectId = this.openKeys[0];
                        //             // //默认加载第一个树形菜单下面的数据
                        //             // this.$store.getters.data().treeDemo1.treeId = this.selectId;
                        //             // this.onChange(this.selectId);
                        //         });
                        // }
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
        updateBefore(formData) { //编辑保存前formData为对象，包括明细表、删除行的Id
            //formData格式：(自己调试出输看)
            // {
            //     mainData: { 主表字段1: 'x1', 主表字段2: 'x2' },
            //     detailData: [{ 明细表字段1: d1 }],
            //     delKeys: null //删除明细表行数据的id
            // }

            //formData.mainData.xxx="xxxx";//还可以继续手动添加值

            //如果需要同时提交其他数据到后台，请设置formData.extra=xxxx
            //后台在表xxxxService.cs中重写Update方法即可从saveDataModel参数中拿到extra提交的对象

            this.$Notice.success({ title: this.detailOptions.cnName + '编辑前：', desc: '提前的数据：' + JSON.stringify(formData) });
            //获取扩展的modelFooter属性text
            console.log(this.$refs.modelFooter.text)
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
        }
    }
};
export default extension;