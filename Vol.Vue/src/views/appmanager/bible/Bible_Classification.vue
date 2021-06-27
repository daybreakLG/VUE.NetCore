<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Classification.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Classification.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'ClassificationId',
                    footer: "Foots",
                    cnName: '类别管理',
                    name: 'bible/Bible_Classification',
                    url: "/Bible_Classification/",
                    sortName: "OrderNo"
                },
                extend: extend,
                editFormFields: {"Name":"","Type":"","ClassificationType":"","IsRecommend":"","OrderNo":"","ParentId":[],"Url":"","Enable":"","Level":"" },
                editFormOptions: [[{"title":"分类名称","field":"Name"},{"dataKey":"classifications","data":[],"title":"上级分类","field":"ParentId","type":"cascader"},
                                {"title":"层级","field":"Level","type":"number",hidden:true },
                                {"title":"类别","field":"Type","type":"number",hidden:true }],//"dataKey":"classification_type","data":[],"required":true,
                              [{"dataKey":"roles","data":[],"title":"会员类型","field":"ClassificationType","type":"select"},
                               {"dataKey":"enable","data":[],"title":"推荐位","field":"IsRecommend","type":"switch"}],
                            
                              [{"title":"分类海报","field":"Url","type":"img"},{"dataKey":"enable","data":[],"title":"是否启用","required":true,"field":"Enable","type":"switch"}],
                              [//{"dataKey":"classifications","data":[],"title":"上级分类","field":"ParentId","type":"cascader"},//
                                {"title":"排序","field":"OrderNo","type":"number"}],
                              ],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'Name',title:'分类名称',type:'string',link:true,width:120,align:'left',sortable:true},
                       {field:'Url',title:'分类海报',type:'img',width:120,align:'left'},
                       {field:'ClassificationType',title:'会员类型',type:'int',bind:{ key:'roles',data:[]},width:120,align:'left'},
                       {field:'IsRecommend',title:'推荐位',type:'int',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'OrderNo',title:'排序',type:'int',width:120,align:'left'},
                       {field:'Type',title:'类别',type:'int',bind:{ key:'classification_type',data:[]},width:120,require:true,align:'left'},
                       {field:'ParentId',title:'上级分类',type:'int',bind:{ key:'classifications',data:[]},width:120,align:'left'},
                       {field:'ClassificationId',title:'ClassificationId',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:120,hidden:true,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,hidden:true,require:true,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:120,hidden:true,align:'left',sortable:true}],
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
