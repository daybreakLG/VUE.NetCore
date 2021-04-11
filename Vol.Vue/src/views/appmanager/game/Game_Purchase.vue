<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Purchase.js此处编写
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
    import extend from "@/extension/appmanager/game/Game_Purchase.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'PurchaseId',
                    footer: "Foots",
                    cnName: '购买记录',
                    name: 'Game_Purchase',
                    url: "/Game_Purchase/",
                    sortName: "PurchaseId"
                },
                extend: extend,
                editFormFileds: {"PurchasesNumber":"","Creator":"","CreateDate":"","SumOfMoney":""},
                editFormOptions: [[{"title":"购买单元数","required":true,"field":"PurchasesNumber","type":"number"}],
                              [{"title":"购买人","field":"Creator"}],
                              [{"title":"购买时间","field":"CreateDate"}],
                              [{"title":"收益金额","required":true,"field":"SumOfMoney","type":"decimal"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'PurchaseId',title:'PurchaseId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'LaunchId',title:'游戏编号',type:'bigint',width:90,require:true,align:'left',sortable:true},
                       {field:'No',title:'游戏编号',type:'bigint',width:120,align:'left'},
                       {field:'SumOfMoney',title:'收益金额',type:'decimal',width:120,require:true,align:'left'},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:120,require:true,align:'left'},
                       {field:'PurchasesNumber',title:'购买单元数',type:'decimal',width:90,require:true,align:'left'},
                       {field:'CreateID',title:'购买人Id',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'购买时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'购买人',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'修改人',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'修改时间',type:'int',width:80,hidden:true,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'AuditID',title:'审核人ID',type:'int',width:120,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'},
                       {field:'Ranking',title:'游戏排名',type:'int',width:120,require:true,align:'left'},
                       {field:'ForecastAverage',title:'预测均值',type:'decimal',width:120,require:true,align:'left'}],
                detail: {
                    cnName:"game_purchase_settings",
                    columns: [{field:'SettingId',title:'SettingId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'PurchaseId',title:'面积',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:90,edit:{type:'select'},require:true,align:'left'},
                       {field:'Day',title:'天',type:'datetime',width:90,edit:{type:'date'},align:'left',sortable:true},
                       {field:'Forecast',title:'预测信息',type:'decimal',width:90,edit:{type:'decimal'},align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'签署时间',type:'int',width:80,hidden:true,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:90,align:'left'}],
                    sortName: "SettingId",
                    key:"SettingId"
                }
            };
        }
    };
    export default vueParam;
</script>
