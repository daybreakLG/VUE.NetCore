<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Topic.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Topic.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'TopicId',
                    footer: "Foots",
                    cnName: '文章管理',
                    name: 'bible/Bible_Topic',
                    url: "/Bible_Topic/",
                    sortName: "TopicId"
                },
                extend: extend,
                editFormFields: {"Title":"","ClassificationId":[],"Url":"","Content":"","Enable":"","OrderNo":""},
                editFormOptions: [[{"title":"标题","field":"Title"}],
                              [{"title":"封面地址","field":"Url","type":"img"},
                               {"dataKey":"classification_topic","data":[],"title":"所属类别","required":true,"field":"ClassificationId","type":"cascader"}],
                              [{"title":"内容","field":"Content","type":"editor"}],
                              [{"dataKey":"enable","data":[],"title":"是否启用","required":true,"field":"Enable","type":"switch"}],
                              [{"title":"排序","field":"OrderNo","type":"number"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'Title',title:'标题',type:'string',link:true,width:120,align:'left',sortable:true},
                       {field:'Content',title:'内容',type:'string',width:120,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'},
                       {field:'ClassificationId',title:'所属类别',type:'bigint',bind:{ key:'classification_topic',data:[]},width:120,require:true,align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:120,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'TopicId',title:'TopicId',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'Creator',title:'发起人',type:'string',width:120,align:'left'},
                       {field:'Url',title:'封面地址',type:'string',width:120,align:'left'},
                       {field:'DetailUrl',title:'文章地址',type:'string',width:120,align:'left'}],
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
