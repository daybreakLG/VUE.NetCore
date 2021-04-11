<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Launch.js此处编写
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
    import extend from "@/extension/appmanager/game/Game_Launch.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'LaunchId',
                    footer: "Foots",
                    cnName: '审核游戏',
                    name: 'Game_Launch',
                    url: "/Game_Launch/",
                    sortName: "LaunchId"
                },
                extend: extend,
                editFormFileds: {"No":"","Crops":"","Measure":"","MeasureYield":"","Area":"","StartDate":"","EndDate":"","GameType":"","UnitPrice":"","UnitsNumber":"","Enable":""},
                editFormOptions: [[{"title":"游戏编号","required":true,"field":"No","disabled":true,"type":"number"},
                               {"title":"农作物","field":"Crops","disabled":true,"type":"text"},
                               {"title":"种植面积","field":"Measure","disabled":true,"type":"decimal"},
                               {"title":"单位面积产量","field":"MeasureYield","disabled":true,"type":"decimal"}],
                              [{"dataKey":"city","title":"地区","required":true,"field":"Area","disabled":true,"type":"select"},
                               {"title":"起始时间","field":"StartDate","disabled":true,"type":"date"},
                               {"title":"截止时间","field":"EndDate","disabled":true,"type":"date"}],
                              [{"dataKey":"gametype","title":"游戏类型","field":"GameType","type":"select"},
                               {"title":"单价","required":true,"field":"UnitPrice","type":"decimal"},
                               {"title":"单元数","required":true,"field":"UnitsNumber","type":"number"},
                               {"dataKey":"enable","title":"是否启用","required":true,"field":"Enable","type":"switch"}]],
                searchFormFileds: {"GameType":"","AuditStatus":"","Creator":""},
                searchFormOptions: [[{"dataKey":"gametype","title":"游戏类型","field":"GameType","type":"select"},{"dataKey":"audit","title":"审核状态","field":"AuditStatus","type":"select"}],[{"title":"发起人","field":"Creator","type":"text"}]],
                columns: [{field:'LaunchId',title:'游戏编号',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'No',title:'游戏编号',type:'bigint',link:true,width:120,readonly:true,require:true,align:'left',sortable:true},
                       {field:'Crops',title:'农作物',type:'string',width:120,readonly:true,align:'left'},
                       {field:'Measure',title:'种植面积',type:'decimal',width:120,readonly:true,align:'left'},
                       {field:'MeasureYield',title:'单位面积产量',type:'decimal',width:120,readonly:true,align:'left'},
                       {field:'Area',title:'地区',type:'string',bind:{ key:'city',data:[]},width:120,readonly:true,require:true,align:'left'},
                       {field:'StartDate',title:'起始时间',type:'datetime',width:120,readonly:true,align:'left',sortable:true},
                       {field:'EndDate',title:'截止时间',type:'datetime',width:120,readonly:true,align:'left',sortable:true},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:120,align:'left'},
                       {field:'SumOfMoney',title:'收益金额',type:'decimal',width:120,require:true,align:'left'},
                       {field:'UnitPrice',title:'单价',type:'decimal',width:120,require:true,align:'left'},
                       {field:'UnitsNumber',title:'单元数',type:'int',width:120,require:true,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'ModifyID',title:'修改人',type:'int',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Modifier',title:'修改人',type:'string',width:120,align:'left'},
                       {field:'Creator',title:'发起人',type:'string',width:120,align:'left'},
                       {field:'CreateDate',title:'发起时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'AuditID',title:'审核人ID',type:'int',width:120,align:'left'},
                       {field:'TotalPrice',title:'总投资',type:'decimal',width:120,require:true,align:'left'},
                       {field:'CreateID',title:'发起人',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'ForecastAverage',title:'预测均值',type:'decimal',width:120,require:true,align:'left'},
                       {field:'IsSettlement',title:'是否结算',type:'int',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'}],
                detail: {
                    cnName:"产量设置",
                    columns: [{field:'SettingId',title:'SettingId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'LaunchId',title:'游戏编号',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'Day',title:'第几天',type:'datetime',width:90,edit:{type:'date'},align:'left',sortable:true},
                       {field:'Forecast',title:'预测信息',type:'decimal',width:90,edit:{type:''},align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'创建时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'创建人',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'修改人',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'修改人Id',type:'int',width:80,hidden:true,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,edit:{type:'switch'},require:true,align:'left'}],
                    sortName: "Day",
                    key:"SettingId"
                }
            };
        }
    };
    export default vueParam;
</script>
