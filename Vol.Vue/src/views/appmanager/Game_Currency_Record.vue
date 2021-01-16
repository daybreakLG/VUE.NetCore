<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Currency_Record.js此处编写
 -->
<template>
    <div>
        <view-grid :columns="columns"
                   :detail="detail"
                   :editFormFileds="editFormFileds"
                   :editFormOptions="editFormOptions"
                   :searchFormFileds="searchFormFileds"
                   :searchFormOptions="searchFormOptions"
                   :table="table"
                   :extend="extend">
        </view-grid>
    </div>
</template>

<script>
    import extend from "@/extension/appmanager/Game_Currency_Record.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'Id',
                    footer: "Foots",
                    cnName: '充值提现',
                    name: 'Game_Currency_Record',
                    url: "/Game_Currency_Record/",
                    sortName: "Id"
                },
                extend: extend,
                editFormFileds: {"Type":"","Currency":"","UserId":""},
                editFormOptions: [[{"dataKey":"recharge_withdrawal","title":"操作类别","field":"Type","type":"select"}],
                              [{"title":"充值金额","field":"Currency","type":"decimal"}],
                              [{"title":"用户名","field":"UserId","type":"number"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'Id',title:'Id',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Type',title:'操作类别',type:'int',bind:{ key:'recharge_withdrawal',data:[]},width:120,align:'left',sortable:true},
                       {field:'UserId',title:'用户名',type:'int',width:120,align:'left'},
                       {field:'Currency',title:'充值金额',type:'decimal',width:120,align:'left'},
                       {field:'ModifyDate',title:'操作时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Modifier',title:'操作人',type:'string',width:120,align:'left'},
                       {field:'ModifyID',title:'操作人Id',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'AuditID',title:'审核人ID',type:'int',width:120,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'},
                       {field:'Enable',title:'Enable',type:'sbyte',width:120,require:true,align:'left'}],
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
