//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
import AsyncLoading from "@/components/basic/AsyncLoading.vue";
let extension = {
    components: {//动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader: '',//{ template: "<div>扩展组xx件</div>" },
        gridBody: '',
        gridFooter: '',
        //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
        modelHeader: '',
        modelBody: () => ({ component: import("./Bible_Classification/Bible_ClassificationModelBody.vue"), loading: AsyncLoading }),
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
            //设置treetable的唯一值字段(这个字段的值在表里面必须是唯一的)
            this.rowKey = "ClassificationId";

            // let classification_type = this.getOption("classification_type");
            // var selectOption = this.getFormOption('classification_type');
            let isRecommend = this.getOption("IsRecommend");
            //var isRecommendselection = this.getFormOption('IsRecommend');

            let type = this.$route.params.Type;
            //this.$refs
            //var d=this.$refs.table1.delRow();
            //处理编辑数据 
            this.editFormOptions.forEach(x => {
                x.forEach(item => {
                    if (item.field == 'ClassificationType') {
                        item.onChange = (arr) => {
                            if (arr == 3) {
                                isRecommend.hidden = false;
                                //isRecommend.
                            } else {
                                isRecommend.hidden = true;
                                let selection = this.getFormOption('IsRecommend');
                                this.editFormFields[selection.field] = 0;
                            }
                        }
                    }
                    // if (item.field == 'ParentId') {
                    //     item.onChange = (arr) => {
                    //         if (arr == 3) {
                    //             isRecommend.hidden = false;
                    //             //isRecommend.
                    //         } else {
                    //             isRecommend.hidden = true;
                    //             let selection = this.getFormOption('IsRecommend');
                    //             this.editFormFields[selection.field] = 0;
                    //         }
                    //     }
                    // }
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
                                item.onChange = (arr,index) => {
                                    let selection = this.getFormOption('Level');
                                    this.editFormFields[selection.field] =  arr.length;
                                };
                            });

                        // item.onChange = (arr) => {
                        //     if (arr == 3) {
                        //         isRecommend.hidden = false;
                        //         //isRecommend.
                        //     } else {
                        //         isRecommend.hidden = true;
                        //         let selection = this.getFormOption('IsRecommend');
                        //         this.editFormFields[selection.field] = 0;
                        //     }
                        // }
                    }
                    //跟指定的编辑字段加事件
                    if (item.field == 'Url') {
                        item.fileTypes = ["jpg", "jpeg", "png", "bmp", "gif", "webp", "ico"];
                        // item.autoUpload = false;
                        item.uploadBefore = (files) => {
                            //上传七牛
                            this.dataapi.uploader(files, this.editFormFileds, item.field, "img");
                            return false;
                        }
                    }
                })
            })
        },
        resetAddFormBefore() { //重置新建表单前的内容
            var selection = this.getFormOption('Type');
            var selection = this.getFormOption('Level');
            this.editFormFields[selection.field] = this.$route.params.Type;
            this.editFormFields[selection.field] = this.$route.params.Level;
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
            // debugger
            formData.mainData.Type = this.$route.params.Type;//还可以继续手动添加值
            formData.mainData.Level = this.$route.params.Level;//还可以继续手动添加值
            formData.mainData.IsRecommend = 0;
            if (formData.mainData.ParentId == "") {
                formData.mainData.ParentId = 0;
            }
            //var selection = this.getFormOption('Type');
            //this.editFormFields[selection.field] = this.$route.params.Type;
            //this.editFormFileds[selection.field]=this.$route.params.Type;
            //如果需要同时提交其他数据到后台，请设置formData.extra=xxxx
            //后台在表xxxxService.cs中重写Add方法即可从saveDataModel参数中拿到extra提交的对象
            //this.$Notice.success({ title: this.detailOptions.cnName + '新建前：', desc: '提前的数据：' + JSON.stringify(formData) });
            return true;
        },
        /***加载后台数据见Sys_RoleController.cs文件***/
        searchBefore(params) {
            //查询ViewGird表数据前,param查询参数
            // param.wheres.push({
            //     name: "SchoolId",
            //     value: this.$route.params.SchoolId
            // }) 
            if (!params.wheres.length) {
                params.value = 1;
            }
            params.wheres.push({
                name: "Type",
                value: this.$route.params.Type
            });
            return true;
        },
        updateBefore(formData) { //编辑保存前formData为对象，包括明细表、删除行的Id
            if (formData.mainData.ClassificationType == 4) {
                formData.mainData.IsRecommend = 0;
            }
            if (formData.mainData.ParentId == "") {
                formData.mainData.ParentId = 0;
            }
            formData.mainData.Type = this.$route.params.Type;//还可以继续手动添加值
            formData.mainData.Level = this.$route.params.Level;//还可以继续手动添加值

          
            //jerry 2020.09.05 编辑保存前,复制学校ID属性
            //   rmData.mainData.forEach(x => {
            //         if (x.SchoolId == null) {
            //             x.SchoolId = this.$route.query.SchoolId;
            //         }
            //     });
            return true;
        },
        /***加载后台数据见Sys_RoleController.cs文件***/
        loadTreeChildren(tree, treeNode, resolve) { //加载子节点
            let url = `api/Bible_Classification/getTreeTableChildrenData?classificationId=${tree.ClassificationId}`;
            this.http.post(url, {}).then(result => {
                resolve(result.rows)
            })
        }
    }
};
export default extension;