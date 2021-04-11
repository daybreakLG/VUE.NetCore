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
        dateAddDays(dateStr, dayCount) {
            var tempDate = new Date(dateStr.replace(/-/g, "/"));//把日期字符串转换成日期格式
            var resultDate = new Date((tempDate / 1000 + (86400 * dayCount)) * 1000);//增加n天后的日期
            var resultDateStr = resultDate.getFullYear() + "-" + (resultDate.getMonth() + 1) + "-" + (resultDate.getDate());//将日期转化为字符串格式
            return resultDateStr;
        },
        onInit() {

            //在指定的City列后面手动增加一列
            for (let index = 0; index < this.columns.length; index++) {
                const row = this.columns[index];
                if (row.field != 'No') { continue; }
                //参数配置见文档VolTable组件中columns的属性
                let options = {
                    field: 'oper', title: '操作',
                    type: 'text', width: 100,
                    //返回一个标签
                    formatter: (row) => {
                        if (row.AuditStatus == 1) {
                            if (row.IsSettlement == false) {
                                return '<div style="cursor:pointer;' +
                                    'background:#f815a8;color:white;' +
                                    'width:81px;text-align:center;border-radius:4px;">' +
                                    '结算</div>'
                            } else {
                                return '<div style="cursor:pointer;' +
                                    'background:#f815a8;color:white;' +
                                    'width:81px;text-align:center;border-radius:4px;">' +
                                    '已结算</div>'

                            }
                        }
                    },
                    //触发事件,可以在此事件再打开一个弹出框等操作
                    click: (row, column, event) => {
                        if (row.IsSettlement == false) {
                            this.$Message.info("结算中。。。");
                            let url = "/api/Game_Launch/settlement" + "?id=" + row.LaunchId;
                            this.http.get(url, {}, "结算中....").then(x => {
                                if (x.status) {
                                    this.$success(x.message);
                                    // this.loadingStatus = false;
                                } else {
                                    this.$message.error("结算中出错，联系管理员！");
                                }
                                this.refresh();
                            });
                        }
                    }
                };
                //在city(地区)列后添加一行
                this.columns.splice(index + 1, 0, options)
            }

            // this.columns.push({
            //     title: '操作',
            //     fixed: 'right',
            //     width: 140,
            //     render: (h, { row, column, index }) => {
            //         return h(
            //             "div", { style: {} }, [
            //             h("a", { props: {},
            //                 style: {},
            //                 on: {
            //                     click: (e) => { 
            //                         this.$router.push({
            //                              text: "校区信息",
            //                              name: "school_campuses",
            //                              path: "/School_Campuses/:SchoolId",
            //                              params: {
            //                                   SchoolId: row.SchoolI
            //                              }
            //                         });

            //                     }
            //                 }
            //             },
            //                 "详细"
            //             ),
            //             h(
            //                 "Dropdown", {
            //                 props: {},
            //                 style: {
            //                     "margin-left": "10px"
            //                 },
            //                 on: {
            //                     'on-click': (name) => {
            //                         if (name == 'add') {
            //                             this.add();
            //                         } else if (name == 'update') {
            //                             this.linkData(row);
            //                         } else {
            //                             this.$Message.info(name);
            //                         }
            //                     }
            //                 }
            //             },
            //                 [h('a', {}, ['更多', h('Icon', { props: { type: 'ios-arrow-down' } })]),
            //                 h('DropdownMenu', { slot: "list" }, [h('DropdownItem', { props: { name: 'update' } }, '编辑'),
            //                 h('DropdownItem', { props: { name: 'add' } }, '新建'),
            //                 ])
            //                 ]
            //             )
            //         ])
            //     }
            // })

            this.single = true;//设置只能单选 
            this.selectedlast = true//多选,取最后选中行数据
            //设置表的最大高度
            // this.tableMaxHeight = 820;

            //处理编辑数据

            this.editFormOptions.forEach(x => {

                x.forEach(item => {
                    //跟指定的编辑字段加事件
                    //if
                    if (item.field == 'GameType') {
                        item.onChange = (arr) => {
                            this.$refs.detail.rowData = [];
                            if (arr == 1) {
                                //清楚数据
                                // let select2 = this.getOption("StartDate");
                                //获取编辑值
                                let dayDate = this.editFormFileds.StartDate;
                                for (let index = 0; index < 7; index++) {
                                    //const element = array[index];
                                    var day = this.dateAddDays(dayDate, index);
                                    this.$refs.detail.addRow({ LaunchId: this.editFormFileds.LaunchId, "Day": day, "Forecast": "", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": index });
                                }
                            } else {
                                this.$refs.detail.addRow({ LaunchId: this.editFormFileds.LaunchId, "Day": "", "Forecast": "", "Area": '', "GameType": arr, "Enable": 1, "elementIdex": 0 });
                            }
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