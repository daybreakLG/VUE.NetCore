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
    import extend from "@/extension/appmanager/game/Game_Currency_Record.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'RecordId',
                    footer: "Foots",
                    cnName: '充值提现',
                    name: 'Game_Currency_Record',
                    url: "/Game_Currency_Record/",
                    sortName: "RecordId"
                },
                extend: extend,
                editFormFileds: {"Enable":"","Currency":""},
                editFormOptions: [[{"title":"充值金额","field":"Currency","type":"decimal"},
                               {"dataKey":"enable","title":"是否有效","required":true,"field":"Enable","type":"switch"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'RecordId',title:'RecordId',type:'int',bind:{ key:'recharge_withdrawal',data:[]},width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'CurrencyId',title:'CurrencyId',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Type',title:'操作类别',type:'int',bind:{ key:'recharge_withdrawal',data:[]},width:120,align:'left',sortable:true},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'},
                       {field:'Creator',title:'发起人',type:'string',width:120,align:'left'},
                       {field:'Description',title:'业务描述',type:'string',width:120,align:'left'},
                       {field:'CreateDate',title:'发起时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'CreateID',title:'发起人',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'Currency',title:'充值金额',type:'decimal',width:120,align:'left'},
                       {field:'ModifyDate',title:'操作时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Modifier',title:'操作人',type:'string',width:120,align:'left'},
                       {field:'ModifyID',title:'操作ID',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'AuditID',title:'审核人ID',type:'int',width:120,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'}],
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
