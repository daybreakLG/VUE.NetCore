<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Sponsor_Topic.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Sponsor_Topic.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'SponsorTopicId',
                    footer: "Foots",
                    cnName: '赞助主题',
                    name: 'bible/Bible_Sponsor_Topic',
                    url: "/Bible_Sponsor_Topic/",
                    sortName: "SponsorTopicId"
                },
                extend: extend,
                editFormFields: {"StartDate":"","EndDate":"","Title":"","Content":"","Enable":""},
                editFormOptions: [[{"title":"开始时间","field":"StartDate","type":"date"},
                               {"title":"截止时间","field":"EndDate","type":"date"}],
                              [{"title":"简介","field":"Title","type":"text"}],
                            //   [{"title":"项目详情","field":"Content"}],
                              [{"dataKey":"enable","data":[],"title":"是否启用","required":true,"field":"Enable","type":"switch"}]],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'SponsorTopicId',title:'SponsorTopicId',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Title',title:'简介',type:'string',link:true,width:120,align:'left',sortable:true},
                    //    {field:'Content',title:'项目详情',type:'string',width:120,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,require:true,align:'left'},
                    //    {field:'Creator',title:'发起人',type:'string',width:120,align:'left'},
                    //    {field:'CreateDate',title:'时间',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                    //    {field:'Modifier',title:'Modifier',type:'string',width:120,hidden:true,align:'left'},
                    //    {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                    //    {field:'DetailUrl',title:'DetailUrl',type:'string',width:120,align:'left',hidden:true},
                       {field:'StartDate',title:'开始时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'EndDate',title:'截止时间',type:'datetime',width:120,align:'left',sortable:true}],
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
