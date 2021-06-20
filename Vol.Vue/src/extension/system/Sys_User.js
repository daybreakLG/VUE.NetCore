let extension = {
    components: { //动态扩充组件或组件路径
        //表单header、content、footer对应位置扩充的组件
        gridHeader: () =>
            import ("./Sys_User/Sys_UserGridHeader.vue"),
        gridBody: '',
        gridFooter: '',
        //弹出框(修改、编辑、查看)header、content、footer对应位置扩充的组件
        modelHeader: '',
        modelBody: '',
        modelFooter: ''
    },
    text: "只能看到当前角色下的所有帐号",
    buttons: [], //扩展的按钮
    methods: { //事件扩展
        onInit() {
            this.boxOptions.height = 530;
            this.columns.push({
                title: '操作',
                fixed: 'right',
                width: 140,
                render: (h, { row, column, index }) => {
                    return h(
                        "div", { style: { } }, [
                            // h( 
                            //     "a", {
                            //         props: {},
                            //         style: {},
                            //         on: {
                            //             click: (e) => {
                            //                // e.stopPropagation()
                            //                 //this.$refs.gridHeader.open(row);
                            //                 if (row.Role_Id == 3) {
                            //                     // this.$Message.info("结算中。。。");
                            //                      let url = "/api/Sys_User/SetUserRole" + "?id=" + row.User_Id+"&roleId=4";
                            //                      this.http.get(url, {}, "设置普通用户....").then(x => {
                            //                          if (x.status) {
                            //                              this.$success(x.message);
                            //                          } else {
                            //                              this.$message.error("设置出错，联系管理员！");
                            //                          }
                            //                          this.refresh();
                            //                      });
                            //                  }
                            //                 if (row.Role_Id == 4) {
                            //                    // this.$Message.info("结算中。。。");
                            //                     let url = "/api/Sys_User/Settlement" + "?id=" + row.User_Id+"&roleId=3";
                            //                     this.http.get(url, {}, "设置会员用户....").then(x => {
                            //                         if (x.status) {
                            //                             this.$success(x.message);
                            //                         } else {
                            //                             this.$message.error("设置出错，联系管理员！");
                            //                         }
                            //                         this.refresh();
                            //                     });
                            //                 }
                            //             }
                            //         }
                            //     },
                            //     "切换角色  "
                            // ),
                            h(
                                "a", {
                                    props: {},
                                    style: {},
                                    on: {
                                        click: (e) => {
                                             
                                            var data=e;
                                            e.stopPropagation()
                                            let tigger = false;
                                            this.$Modal.confirm({
                                                title: "重置密码警告!",
                                                content:
                                                    '<p style="color: red;font-weight: bold;letter-spacing: 3px;">确认要重置密码?</p>',
                                                onOk: () => {
                                                    if (tigger) return;
                                                    tigger = true;
                                                    let s = row;
                                                    let url = "/api/Sys_User/modifyResetpwd?userId=" + s.User_Id;
                                                    this.http.post(url, {}, true).then((x) => {
                                                        if (!x.status) {
                                                            return this.$message.error(x.message);
                                                        }else{
                                                            return this.$message.success(x.message);
                                                        }
                                                        this.refresh();
                                                    });

                                                    //   let url = this.getUrl(this.const.DEL);
                                                    //   this.http.post(url, delKeys, "正在删除数据....").then(x => {
                                                    //     if (!x.status) return this.$error(x.message);
                                                    //     this.$success(x.message);
                                                    //     //删除后
                                                    //     if (!this.delAfter(x)) {
                                                    //       return;
                                                    //     }
                                                    //     this.refresh();
                                                    //   });

                                                } //, onCancel: () => {}
                                            });

                                            // this.$confirm("12345678", '重置密码', {  confirmButtonText: '确定',  type: 'success',  center: true
                                            // }).then(() => {
                                            //     alert("成功!")
                                            // })
                                            //this.$refs.gridHeader.open(row);
                                        }
                                    }
                                },
                                "重置密码"
                            ),
                            // h(
                            //     "Dropdown", {
                            //         props: {},
                            //         style: {
                            //             "margin-left": "10px"
                            //         },
                            //         on: {
                            //             'on-click': (name) => {
                            //                 if (name == 'add') {
                            //                     this.add();
                            //                 } else if (name == 'update') {
                            //                     this.linkData(row);
                            //                 } else {
                            //                     this.$Message.info(name);
                            //                 }
                            //             }
                            //         }
                            //     }, [h('a', {}, ['更多', h('Icon', { props: { type: 'ios-arrow-down' } })]),
                            //         h('DropdownMenu', { slot: "list" }, [h('DropdownItem', { props: { name: 'update' } }, '编辑'),
                            //             h('DropdownItem', { props: { name: 'add' } }, '新建'),
                            //         ])
                            //     ]
                            // )
                        ])
                }
            })
        },
        onInited() {

            var columnIndex = this.columns.findIndex(x => {
              
                if(x.field == 'Role_Id'){
                    //返回一个标签
                    x.formatter=(row) => {
                        //if (row.Role_Id == 1) {
                            if (row.Role_Id == 3) {
                                return '<div  class="ivu-tag ivu-tag-cyan ivu-tag-checked" ' +
                                   // ' style="cursor:pointer; line-height: 20px; background: #e6f7ff;border-color: #91d5ff;width:81px;text-align:center;border-radius:4px;"'+
                                    '>' + '会员用户</div>'
                            }
                            if (row.Role_Id == 4)  {
                                return '<div  class="ivu-tag ivu-tag-blue ivu-tag-checked"' +
                                    //'style="cursor:pointer;line-height: 20px;background: #e6fffb;border-color: #87e8de;width:81px;text-align:center;border-radius:4px;"' +
                                    '>' +'普通用户</div>'

                            }
                        //}
                    },
                     //触发事件,可以在此事件再打开一个弹出框等操作
                     x.click=(row, column, event) => {
                        //this.$refs.modelBody.open(row);
                        //触发事件,可以在此事件再打开一个弹出框等操作
                        if (row.Role_Id == 3) {
                             let url = "/api/Sys_User/Settlement" + "?id=" + row.User_Id+"&roleId=4";
                             this.http.get(url, {}, "设置普通用户....").then(x => {
                                 if (x.status) {
                                     this.$success(x.message);
                                 } else {
                                     this.$message.error("设置出错，联系管理员！");
                                 }
                                 this.refresh();
                             });
                         }
                        if (row.Role_Id == 4) {
                           // this.$Message.info("结算中。。。");
                            let url = "/api/Sys_User/Settlement" + "?id=" + row.User_Id+"&roleId=3";
                            this.http.get(url, {}, "设置会员用户....").then(x => {
                                if (x.status) {
                                    this.$success(x.message);
                                } else {
                                    this.$message.error("设置出错，联系管理员！");
                                }
                                this.refresh();
                            });
                        }
                    }
                }
            })
        },
        addAfter(result) { //用户新建后，显示随机生成的密码
            if (!result.status) {
                return true;
            }
            //显示新建用户的密码
            //2020.08.28优化新建成后提示方式
            this.$confirm(result.message, '新建用户成功', {
                confirmButtonText: '确定',
                type: 'success',
                center: true
            }).then(() => {})

            this.boxModel = false;
            this.refresh();
            return false;
        },
        modelOpenAfter() {
            //点击弹出框后，如果是编辑状态，禁止编辑用户名，如果新建状态，将用户名字段设置为可编辑
            let isEDIT = this.currentAction == this.const.EDIT;
            this.editFormOptions.forEach(item => {
                item.forEach(x => {
                        if (x.field == "UserName") {
                            this.$set(x, "disabled", isEDIT)
                        }
                    })
                    //不是新建，性别默认值设置为男
                if (!isEDIT) {
                    this.editFormFileds.Gender = "0";
                }
            })
        }

    }
};
export default extension;