<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Launch_Settings.js此处编写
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
    import extend from "@/extension/appmanager/Game_Launch_Settings.js";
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
                    cnName: '游戏设置',
                    name: 'Game_Launch_Settings',
                    url: "/Game_Launch_Settings/",
                    sortName: "Day"
                },
                extend: extend,
                editFormFileds: {"Day":"","Forecast":"","Area":"","GameType":"","Enable":""},
                editFormOptions: [[{"title":"第几天","field":"Day","type":"number"}],
                              [{"title":"预测信息","field":"Forecast","type":"decimal"}],
                              [{"dataKey":"city","title":"地区","field":"Area","type":"select"}],
                              [{"dataKey":"gametype","title":"游戏类型","field":"GameType","type":"select"}],
                              [{"dataKey":"enable","title":"是否有效","required":true,"field":"Enable","type":"switch"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'SettingId',title:'SettingId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'LaunchId',title:'游戏编号',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'Day',title:'第几天',type:'int',width:90,align:'left'},
                       {field:'Forecast',title:'预测信息',type:'decimal',width:90,align:'left'},
                       {field:'Area',title:'地区',type:'string',bind:{ key:'city',data:[]},width:90,hidden:true,align:'left'},
                       {field:'GameType',title:'游戏类型',type:'int',bind:{ key:'gametype',data:[]},width:90,align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'创建时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'创建人',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'修改人',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'修改人Id',type:'datetime',width:80,hidden:true,align:'left',sortable:true},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'}],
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
