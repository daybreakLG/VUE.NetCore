<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Video_Task.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Video_Task.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'TasksId',
                    footer: "Foots",
                    cnName: '视频作业',
                    name: 'bible/Bible_Video_Task',
                    url: "/Bible_Video_Task/",
                    sortName: "TasksId"
                },
                extend: extend,
                editFormFields: {},
                editFormOptions: [],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'TasksId',title:'TasksId',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'VideoId',title:'VideoId',type:'bigint',width:120,require:true,align:'left',sortable:true},
                       {field:'OrderNo',title:'排序',type:'int',width:120,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',width:120,align:'left'},
                       {field:'Content',title:'内容',type:'string',width:120,align:'left'},
                       {field:'CreateDate',title:'CreateDate',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Creator',title:'Creator',type:'string',width:120,align:'left'},
                       {field:'Modifier',title:'Modifier',type:'string',width:120,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:120,align:'left',sortable:true}],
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
