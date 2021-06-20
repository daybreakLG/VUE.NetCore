<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/system/system/Sys_User.js此处编写
 -->
<template>
    <div>
        <view-grid
                   ref="grid"
                   :columns="columns"
                   :detail="detail"
                   :editFormFields="editFormFields"
                   :editFormFileds="editFormFields"
                   :editFormOptions="editFormOptions"
                   :searchFormFields="searchFormFields"
                   :searchFormFileds="searchFormFields"
                   :searchFormOptions="searchFormOptions"
                   :table="table"
                   :extend="extend">
        </view-grid>
    </div>
</template>

<script>
    import extend from "@/extension/system/Sys_User.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'User_Id',
                    footer: "Foots",
                    cnName: '用户管理',
                    name: 'system/Sys_User',
                    url: "/Sys_User/",
                    sortName: "User_Id"
                },
                extend: extend,
                editFormFields: {"UserName":"","UserTrueName":"","Role_Id":[],"IsRegregisterPhone":"","Address":"","Mobile":"","Gender":"","Enable":"","Email":"","OrderNo":"","CreateDate":"","Creator":"","Remark":"","HeadImageUrl":""},
                editFormOptions: [
                              [{"title":"用户名","required":true,"field":"UserName","disabled":true}, {"title":"用户真实姓名","field":"UserTrueName","type":"text"}],
                              [{"dataKey":"tree_roles","data":[],"title":"角色","field":"Role_Id","type":"cascader"}, {"dataKey":"enable","data":[],"title":"是否可用","required":true,"field":"Enable","type":"drop"}],
                            //  [{"title":"地址","field":"Address","type":"text"}, {"title":"电话","field":"Mobile","type":"number"}],
                            //  [ {"title":"排序号","field":"OrderNo","type":"number"} , {"dataKey":"isphone","data":[],"title":"是否手机用户","required":true,"field":"IsRegregisterPhone","type":"drop"}],
                            //  [{"dataKey":"gender","data":[],"title":"性别","field":"Gender","type":"drop"} ,{"title":"Email","field":"Email","type":"text"}],
                            //  [{"title":"注册时间","field":"CreateDate","disabled":true},   {"title":"创建人","field":"Creator","disabled":true}],
                               [{"title":"头像","field":"HeadImageUrl","type":"img"}],
                               [{"title":"手机","field":"Mobile","type":"number"},{"title":"备注","field":"Remark","colSize":12,"type":"textarea"}]
                              ],
                searchFormFields: {"UserName":"","Role_Id":[],"PhoneNo":"","Mobile":""
                //"Gender":"","DeptName":"","Token":"","AppType":"","UserTrueName":"","CreateDate":"","IsRegregisterPhone":"",
                //"Enable":"","LastLoginDate":"","Address":"","Email":""
                },
                searchFormOptions: [
                    [{"title":"用户名","field":"UserName"},{"title":"用户真实姓名","field":"UserTrueName"},{"title":"手机号","field":"Mobile"},{"title":"手机号","field":"PhoneNo"},{"dataKey":"tree_roles","data":[],"title":"角色","field":"Role_Id","type":"cascader"}]
                    // [,{"title":"部门","field":"DeptName"},{"title":"Token","field":"Token"}],
                    // [{"dataKey":"ut","data":[],"title":"登陆设备类型","field":"AppType","type":"dropList"},
                    // {"dataKey":"isphone","data":[],"title":"是否手机用户","field":"IsRegregisterPhone","type":"drop"},
                    // {"dataKey":"gender","data":[],"title":"性别","field":"Gender","type":"drop"}],[{"dataKey":"enable","data":[],"title":"是否可用","field":"Enable","type":"drop"},
                    // {"title":"地址","field":"Address"},{"title":"Email","field":"Email"}],
                    // [{"title":"注册时间","field":"CreateDate","type":"datetime"},{"title":"最后登陆时间","field":"LastLoginDate","type":"datetime"}]
                    ],
                columns: [{field:'UserName',title:'用户名',type:'string',link:true,sort:true,width:120,readonly:true,require:true,align:'left',sortable:true},
                       {field:'Role_Id',title:'角色',type:'int',bind:{ key:'tree_roles',data:[]},width:150,align:'left'},
                       {field:'User_Id',title:'User_Id',type:'int',width:90,readonly:true,require:true,align:'left',hidden:true},
                       {field:'Gender',title:'性别',type:'int',bind:{ key:'gender',data:[]},width:100,hidden:true,align:'left'},
                       {field:'HeadImageUrl',title:'头像',type:'img',width:150,align:'left'},
                       {field:'Dept_Id',title:'Dept_Id',type:'int',width:90,hidden:true,align:'left'},
                       {field:'DeptName',title:'部门',type:'string',width:150,hidden:true,align:'left'},
                       {field:'Role_Id',title:'角色',type:'int',bind:{ key:'roles',data:[]},width:120,require:true,align:'left'},
                       {field:'RoleName',title:'RoleName',type:'string',width:90,hidden:true,require:true,align:'left'},
                       {field:'RoleName',title:'RoleName',type:'string',width:90,hidden:true,align:'left'},
                       {field:'Token',title:'Token',type:'string',width:180,hidden:true,align:'left'},
                       {field:'AppType',title:'登陆设备类型',type:'int',bind:{ key:'ut',data:[]},width:150,hidden:true,align:'left'},
                       {field:'UserTrueName',title:'真实姓名',type:'string',width:120,require:true,align:'left'},
                       {field:'UserTrueName',title:'用户真实姓名',type:'string',width:150,align:'left'},
                       {field:'CreateDate',title:'注册时间',type:'datetime',width:150,readonly:true,align:'left',sortable:true},
                       {field:'IsRegregisterPhone',title:'手机用户',type:'int',bind:{ key:'isphone',data:[]},width:120,hidden:true,require:true,align:'left'},
                       {field:'PhoneNo',title:'手机号',type:'string',width:150,hidden:true,require:true,align:'left'},
                       {field:'IsRegregisterPhone',title:'是否手机用户',type:'int',bind:{ key:'isphone',data:[]},width:120,hidden:true,require:true,align:'left'},
                       {field:'PhoneNo',title:'手机号',type:'string',width:150,align:'left'},
                       {field:'Tel',title:'Tel',type:'string',width:90,hidden:true,align:'left'},
                       {field:'CreateID',title:'CreateID',type:'int',width:90,hidden:true,align:'left'},
                       {field:'Creator',title:'创建人',type:'string',width:130,hidden:true,readonly:true,align:'left'},
                       {field:'Enable',title:'是否可用',type:'sbyte',bind:{ key:'enable',data:[]},width:90,hidden:true,require:true,align:'left'},
                       {field:'ModifyID',title:'ModifyID',type:'int',width:90,hidden:true,align:'left'},
                       {field:'Modifier',title:'修改人',type:'string',width:130,hidden:true,readonly:true,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:90,hidden:true,readonly:true,align:'left',sortable:true},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:90,hidden:true,align:'left'},
                       {field:'Auditor',title:'审核人',type:'string',width:90,hidden:true,align:'left'},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:150,hidden:true,align:'left',sortable:true},
                       {field:'LastLoginDate',title:'最后登陆时间',type:'datetime',width:150,hidden:true,align:'left',sortable:true},
                       {field:'LastModifyPwdDate',title:'最后密码修改时间',type:'datetime',width:150,hidden:true,align:'left',sortable:true},
                       {field:'Address',title:'地址',type:'string',width:190,hidden:true,align:'left'},
                       {field:'Mobile',title:'电话',type:'string',width:140, align:'left'},
                       {field:'Email',title:'Email',type:'string',width:140,hidden:true,align:'left'},
                       {field:'Remark',title:'备注',type:'string',width:180,hidden:true,align:'left'},
                       {field:'OrderNo',title:'排序号',type:'int',width:90,hidden:true,align:'left'},
                       {field:'FrontOfIDCard',title:'FrontOfIDCard',type:'string',width:120,hidden:true,align:'left'},
                       {field:'ReverseOfIDCard',title:'ReverseOfIDCard',type:'string',width:120,hidden:true,align:'left'},
                       {field:'BankAccount',title:'BankAccount',type:'bigint',width:120,hidden:true,align:'left'},
                       {field:'OpeningBank',title:'OpeningBank',type:'string',width:120,hidden:true,align:'left'}],
                detail: {
                    cnName:"#detailCnName",
                    columns: [],
                    sortName: "",
                    key:""
                }
            };
        }
    };
    export default vueParam;
</script>
