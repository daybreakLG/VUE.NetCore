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
    import extend from "@/extension/appmanager/Game_Launch.js";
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
                    cnName: '预测审核',
                    name: 'Game_Launch',
                    url: "/Game_Launch/",
                    sortName: "LaunchId"
                },
                extend: extend,
                editFormFileds: {"GameType":"","Measure":"","Yield":"","UnitPrice":"","Area":"","UnitsNumber":"","EndDate":"","StartDate":"","Creator":"","CreateDate":""},
                editFormOptions: [[{"dataKey":"gametype","title":"游戏类型","field":"GameType","type":"select"},
                               {"title":"种植面积","field":"Measure","type":"decimal"}],
                              [{"title":"单位面积产量","field":"Yield","type":"decimal"},
                               {"title":"单价","field":"UnitPrice","type":"decimal"}],
                              [{"dataKey":"city","title":"地区","field":"Area","type":"select"},
                               {"title":"单元数","field":"UnitsNumber","type":"number"}],
                              [{"title":"截止时间","field":"EndDate","type":"date"},
                               {"title":"起始时间","field":"StartDate","type":"date"}],
                              [{"title":"发起人","field":"Creator"},
                               {"title":"发起时间","field":"CreateDate","type":"date"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'LaunchId',title:'LaunchId',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:120,align:'left',sortable:true},
                       {field:'Measure',title:'种植面积',type:'decimal',width:120,align:'left'},
                       {field:'Yield',title:'单位面积产量',type:'decimal',width:120,align:'left'},
                       {field:'Area',title:'地区',type:'string',bind:{ key:'city',data:[]},width:120,align:'left'},
                       {field:'UnitPrice',title:'单价',type:'decimal',width:120,align:'left'},
                       {field:'UnitsNumber',title:'单元数',type:'int',width:120,align:'left'},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Enable',title:'Enable',type:'sbyte',width:120,align:'left'},
                       {field:'ModifyID',title:'修改人',type:'int',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Modifier',title:'修改人',type:'string',width:120,align:'left'},
                       {field:'EndDate',title:'截止时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'StartDate',title:'起始时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Creator',title:'发起人',type:'string',width:120,align:'left'},
                       {field:'CreateDate',title:'发起时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'CreateID',title:'发起人',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'AuditID',title:'审核人ID',type:'int',width:120,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'}],
                detail: {
                    cnName:"产量设置",
                    columns: [{field:'SettingId',title:'SettingId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'LaunchId',title:'面积',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'Day',title:'第几天',type:'int',width:90,edit:{type:''},align:'left'},
                       {field:'Forecast',title:'预测信息',type:'decimal',width:90,edit:{type:''},align:'left'},
                       {field:'Area',title:'地区',type:'string',bind:{ key:'city',data:[]},width:90,edit:{type:'select'},align:'left'},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:90,edit:{type:'select'},align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'修改时间',type:'datetime',width:80,hidden:true,align:'left',sortable:true}],
                    sortName: "Day",
                    key:"SettingId"
                }
            };
        }
    };
    export default vueParam;
</script>
