<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Resource.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Resource.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'ResourceId',
                    footer: "Foots",
                    cnName: '作业管理',
                    name: 'bible/Bible_Resource',
                    url: "/Bible_Resource/",
                    sortName: "ResourceId"
                },
                extend: extend,
                editFormFields: {"Enable":""},
                editFormOptions: [[{"dataKey":"enable","data":[],"title":"是否显示","field":"Enable","type":"switch"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'ResourceId',title:'ResourceId',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'RelationId',title:'所属视频',type:'bigint',width:120,require:true,align:'left',sortable:true,hidden:true},
                       {field:'Title',title:'所属视频',type:'string',width:120},
                       {field:'ResourseType',title:'类型',type:'sbyte',bind:{ key:'resourse_type',data:[]},width:120,require:true,align:'left'},
                       {field:'Content',title:'内容',type:'string',width:120,align:'left'},
                       {field:'Tel',title:'手机号码',type:'bigint',width:120,align:'left'},
                       {field:'Enable',title:'是否显示',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'CreateDate',title:'创建时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Creator',title:'创建人',type:'string',width:120,align:'left'},
                       {field:'CreateID',title:'创建人',type:'int',width:120,hidden:true,require:true,align:'left'}],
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
