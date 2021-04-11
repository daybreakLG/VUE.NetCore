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
        // getFormOption(field) {
        //     let option;
        //     this.editFormOptions.forEach(x => {
        //         x.forEach(item => {
        //             if (item.field == field) {
        //                 option = item;
        //             }
        //         })
        //     })
        //     return option;
        // },
        onInit() {

            //处理编辑数据 
            this.editFormOptions.forEach(x => {
                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    //if
                    if (item.field == 'Type') {
                        item.onChange = (arr) => {
                            //this.$refs.detail.rowData = [];
                            // if (arr == 1) {
                            //  
                            //清楚数据
                            //let select2 = this.getOption("ParentId");
                            //获取编辑值
                            //alert(select2)
                            // } else {
                            // this.$refs.detail.addRow({ LaunchId: this.editFormFileds.LaunchId, "Day": "", "Forecast": "", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": 0 });
                            //}
                            // this.getFormOption('City')
                            this.editFormFields.ParentId='';
                            let parents = this.getOption("ParentId");
                            parents.value ='';
                            let url = "/api/Bible_Classification/getChildTopic" + "?type=" + arr;
                            this.http.get(url, {}, true)
                                .then((result) => {

                                    let treedate = this.base.convertTree(result.data, (node, data, isRoot) => {
                                        //设定其他字段属性
                                        //node当前遍历的节点：{ name: 'tree1', id: 1, parentId: 0 }
                                        //data整个数据源
                                        //isRoot是否为根节点，一级节点 
                                        //添加一些别的属性
                                        node.value = node.name;
                                        node.label = node.name;
                                        node.text = node.name;
                                    });
                                    parents.data=treedate;
                                    // if (!result.status) return this.$message.error(result.message);
                                    // this.data.splice(0);
                                    // this.data = result.data;
                                    // this.data.forEach((x) => {
                                    //   if (x.parentId == 0) {
                                    //     x.lv = 1;
                                    //     x.children = [];
                                    //     this.tree.push(x);
                                    //     this.getTree(x.id, x);
                                    //   }
                                    // });
                                    // this.openKeys.push(this.tree[0].id);
                                    // this.selectId = this.openKeys[0];
                                    // //默认加载第一个树形菜单下面的数据
                                    // this.$store.getters.data().treeDemo1.treeId = this.selectId;
                                    // this.onChange(this.selectId);
                                });
                        }
                    }
                    // if (item.field == 'ParentId') {
                    //     item.onChange = (arr) => {
                    //         alert(arr)
                    //         //this.$refs.detail.rowData = [];
                    //        // if (arr == 1) {
                    //          //  
                    //             //清楚数据
                    //             //let select2 = this.getOption("ParentId");
                    //             //获取编辑值
                    //             //alert(select2)
                    //        // } else {
                    //            // this.$refs.detail.addRow({ LaunchId: this.editFormFileds.LaunchId, "Day": "", "Forecast": "", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": 0 });
                    //         //}
                    //          //设置为级联类型(必须)
                    //     item.type = "cascader";
                    //     //初始一个空的数据源(必须)
                    //     item.data = [];
                    //         let url = "/api/Bible_Classification/getChildTopic" + "?type=1";
                    //         this.http.get(url, {}, true)
                    //           .then((result) => {

                    //             item.data.push(...result);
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
                    //           });

                    //     }

                    //     //从后台接口返回数据源,格式见iview组件result(建议在modelOpenBefore方法中设置数据源)
                    //     //this.http.post("xxx").then(result=>{
                    //      //   item.data.push(...result);
                    //         //result数据格式或见iview组件cascader数据源配置格式
                    //         // [{
                    //         //   value: "北京",
                    //         //   label: "北京",
                    //         //   children: [
                    //         //     { value: "天坛", label: "天坛" },
                    //         //     { value: "王府井", label: "王府井" }
                    //         //   ]
                    //         // }];
                    //    // })

                    //   }
                })
            })
        }
    }
};
export default extension;