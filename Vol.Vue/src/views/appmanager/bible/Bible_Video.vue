<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Video.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Video.js";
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
                editFormFields: {"ClassificationId":[],"Title":"","VideoUrl":"","AudioUrl":"","taskone":"","tasktwo":"","Enable":"","OrderNo":""},
                editFormOptions: [[{"dataKey":"classification_voids","data":[],"title":"","required":true,"field":"ClassificationId","type":"cascader"}],
                              [{"title":"标题","field":"Title"}],
                              [{"title":"视频文件","field":"VideoUrl","type":"file","maxSize":10}],
                              [{"title":"音频文件","field":"AudioUrl","type":"file"}],
                              [{"title":"作业一","field":"taskone","type":"textarea"}],
                              [{"title":"作业二","field":"tasktwo","type":"textarea"}],
                              [{"dataKey":"enable","data":[],"title":"是否启用","field":"Enable","type":"switch"}],
                              [{"title":"排序","field":"OrderNo","type":"number"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'VideoId',title:'VideoId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Title',title:'标题',type:'string',link:true,width:220,align:'left',sortable:true},
                       {field:'VideoUrl',title:'视频文件',type:'string',width:90,align:'left'},
                       {field:'AudioUrl',title:'音频文件',type:'string',width:90,align:'left'},
                       {field:'taskone',title:'作业一',type:'string',width:90,align:'left'},
                       {field:'tasktwo',title:'作业二',type:'string',width:90,align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:90,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:130,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:90,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'ClassificationId',title:'ClassificationId',type:'bigint',bind:{ key:'classification_voids',data:[]},width:90,require:true,align:'left'}],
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
