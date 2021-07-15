<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Livestreaming.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Livestreaming.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'LiveId',
                    footer: "Foots",
                    cnName: '直播设置',
                    name: 'bible/Bible_Livestreaming',
                    url: "/Bible_Livestreaming/",
                    sortName: "LiveId"
                },
                extend: extend,
                editFormFields: {"Name":"","VideoUrl":"","Url":"","RoleId":"","OrderNo":"","Enable":""},
                editFormOptions: [[{"title":"名称","field":"Name","type":"text"}],
                              [{"title":"直播地址","field":"VideoUrl","type":"text"}],
                              [{"title":"海报地址","field":"Url","type":"img"}],
                              [{"dataKey":"roles","data":[],"title":"角色","field":"RoleId","type":"select",readonly:true}],
                              [{"title":"排序","field":"OrderNo","type":"number"}],
                              [{"dataKey":"enable","data":[],"title":"是否启用","required":true,"field":"Enable","type":"switch"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [
                       {field:'LiveId',title:'LiveId',type:'int',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Name',title:'名称',link:true, type:'string',width:90,align:'left',sortable:true},
                       {field:'Url',title:'海报地址',type:'img',width:90,align:'left'},
                       {field:'VideoUrl',title:'直播地址',type:'string',width:120,align:'left'},
                       {field:'RoleId',title:'角色',type:'int',bind:{ key:'roles',data:[]},width:90,align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:90,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:90,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,hidden:true,require:true,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,hidden:true,require:true,align:'left'},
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
