<template>
    <div>
        <view-grid :columns="columns"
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
    import extend from "./table.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'VideoId',
                    footer: "Foots",
                    cnName: '视频管理',
                    name: 'bible/Bible_Video',
                    url: "/Bible_Video/",
                    sortName: "VideoId"
                },
                extend: extend,
                editFormFields: {"ClassificationId":[],"Title":"","VideoUrl":"","AudioUrl":"","Enable":"","OrderNo":""},
                editFormOptions: [[{"title":"标题","field":"Title"},
                               {"dataKey":"classification_voids","data":[],"title":"所属类别","required":true,"field":"ClassificationId","type":"cascader"}],
                              [{"title":"视频文件","field":"VideoUrl","type":"file"},
                               {"title":"音频文件","field":"AudioUrl","type":"file"},
                               ],
                              [{"title":"排序","field":"OrderNo","type":"number"},
                               {"dataKey":"enable","data":[],"title":"是否启用","field":"Enable","type":"switch"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'VideoId',title:'VideoId',type:'int',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Title',title:'标题',type:'string',link:true,width:150,align:'left',sortable:true},
                       {field:'VideoUrl',title:'视频文件',type:'file',width:120,align:'left',isqiniu:true},//表示上传到七牛,
                       {field:'AudioUrl',title:'音频文件',type:'file',width:120,align:'left',isqiniu:true},
                       {field:'OrderNo',title:'排序',type:'int',width:45,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:45,align:'left'},
                       {field:'ClassificationId',title:'所属类别',type:'int',bind:{ key:'classification_voids',data:[]},width:90,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,hidden:true,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,hidden:true,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,hidden:true,align:'left',sortable:true}],
                detail: {
                    cnName:"布置作业",
                    columns: [{field:'Content',title:'内容',type:'string',width:120,edit:{type:'textarea'},align:'left',sortable:true},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,edit:{type:'switch'},align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:120,edit:{type:'number'},align:'left'},
                       {field:'TaskId',title:'TaskId',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'VideoId',title:'VideoId',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:120,hidden:true,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true}],
                    sortName: "TaskId",
                    key:"TaskId"
                }
            };
        }
    };
    export default vueParam;
</script>
