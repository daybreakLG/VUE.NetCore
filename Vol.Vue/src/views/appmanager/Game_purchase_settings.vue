<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Purchase_Settings.js此处编写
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
    import extend from "@/extension/appmanager/Game_Purchase_Settings.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'SettingId',
                    footer: "Foots",
                    cnName: '预测信息',
                    name: 'Game_Purchase_Settings',
                    url: "/Game_Purchase_Settings/",
                    sortName: "SettingId"
                },
                extend: extend,
                editFormFileds: {"GameType":"","Day":"","Forecast":""},
                editFormOptions: [[{"dataKey":"gametype","title":"游戏类型","required":true,"field":"GameType","type":"select"}],
                              [{"title":"天","field":"Day","type":"date"}],
                              [{"title":"预测信息","field":"Forecast","type":"decimal"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'SettingId',title:'SettingId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'PurchaseId',title:'面积',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:90,require:true,align:'left'},
                       {field:'Day',title:'天',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Forecast',title:'预测信息',type:'decimal',width:90,align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'签署时间',type:'datetime',width:80,hidden:true,align:'left',sortable:true},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:90,align:'left'}],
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
