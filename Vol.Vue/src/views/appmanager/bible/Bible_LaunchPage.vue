<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_LaunchPage.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_LaunchPage.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'PageId',
                    footer: "Foots",
                    cnName: '启动页',
                    name: 'bible/Bible_LaunchPage',
                    url: "/Bible_LaunchPage/",
                    sortName: "PageId"
                },
                extend: extend,
                editFormFields: {"Name":"","Url":"","OrderNo":"","Enable":""},
                editFormOptions: [[{"title":"名称","field":"Name"}],
                              [{"title":"海报","field":"Url","type":"img"}],
                              [{"title":"排序","field":"OrderNo","type":"number"}],
                              [{"dataKey":"enable","data":[],"title":"是否启用","required":true,"field":"Enable","type":"switch"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'PageId',title:'PageId',type:'int',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Name',title:'名称',type:'string',width:120,align:'left',sortable:true},
                       {field:'Url',title:'海报',type:'img',width:90,align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:90,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:90,require:true,align:'left'},
                       {field:'Creator',title:'Creator',type:'string',width:130,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,hidden:true,require:true,align:'left',sortable:true},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,hidden:true,align:'left',sortable:true}],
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
