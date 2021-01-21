//author:jxx
//此处是对表单的方法，组件，权限操作按钮等进行任意扩展(方法扩展可参照SellOrder.js)
let extension = {
    components: {//动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader: '',//{ template: "<div>扩展组xx件</div>" },
        gridHeader: '',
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
            this.single = true;//设置只能单选 
            this.selectedlast = true//多选,取最后选中行数据
            //设置表的最大高度
            this.tableMaxHeight = 420;

            //处理编辑数据
            this.editFormOptions.forEach(x => {
                let start=x;
                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    //if
                    if (item.field == 'GameType') {
                        item.onChange = (arr) => {
                            if (arr == 1) {
                                // {"SettingId":16,"LaunchId":53,"Day":"2021-01-14","Forecast":"1","Area":null,"GameType":null,"CreateID":1,"CreateDate":"2021-01-21 23:23:27","Creator":"超级管理员","ModifyDate":null,"Modifier":null,"ModifyID":null,"Enable":0,"elementIdex":0}
                                //if(x.s)
                                var remarkOption = this.getFormOption("Remark");
                                this.$set(remarkOption, "hidden", val == "2")

                                for (let index = 0; index < 7; index++) {
                                    //const element = array[index];
                                    var day = "";
                                    this.$refs.detail.addRow({ "Day": day, "Forecast": "", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": index });
                                }
                            } else {
                                this.$refs.detail.addRow({ "Day": "", "Forecast": "1", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": 0 });
                            }

                            //this.detailOptions.columns.da
                            //alert(123);

                            // let date = new Date();
                            // var outTradeNo = date.getFullYear().toString() + (date.getMonth() + 1).toString() + date.getDate().toString();//
                            // this.editFormFileds.MadeNo = (arr ? arr : "") + outTradeNo;
                        }
                    }
                })
            })
        },
        //打开编辑之前属性编辑
        modelOpenAfter() {
            //获取当前弹出框是新建还是编辑状态
            let isEDIT = this.currentAction == this.const.EDIT;
            //点击弹出框后，如果是编辑状态，禁止编辑帐号，如果新建状态，将帐号字段设置为可编辑
            this.editFormOptions.forEach(item => {
                item.forEach(x => {
                        //如果是编辑帐号设置为只读
                        if (x.field == "StartDate") {
                            //disabled是editFormOptions的动态属性，这里只能通过this.$set修改值
                            this.$set(x, "disabled", isEDIT)
                        }
                       
                    })
               //不是新建，性别默认值设置为男
                // if (!isEDIT) {
                //     this.editFormFields.Gender = "0";
                // }
            })
        },
        onInited() {
            //onInited方法设置从表编辑时实时计算值
            // this.detailOptions.columns.forEach(x => {
            //     if (x.field == 'Qty') {
            //         //强烈建议此处将eidt设置为null不开启编辑
            //         x.edit = null;
            //         x.formatter = (row) => {
            //            //可以设置计算规则 ，如：
            //            //return row.x1 *  row.x2
            //             return row.MO * 2
            //         }
            //     }
            // })
        },
        addRow() {
            // alert(123);
            this.$refs.detail.addRow({});
            //  this.detailOptions.columns.push({});
        },

    }
};
export default extension;