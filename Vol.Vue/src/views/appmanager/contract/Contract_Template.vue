<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Contract_Template.js此处编写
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
    import extend from "@/extension/appmanager/contract/Contract_Template.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'Id',
                    footer: "Foots",
                    cnName: '合同范文管理',
                    name: 'Contract_Template',
                    url: "/Contract_Template/",
                    sortName: "AuditDate"
                },
                extend: extend,
                editFormFileds: {"Name":"","Type":"","No":"","CreateDate":"","Creator":"","Enable":""},
                editFormOptions: [[{"dataKey":"contract","title":"合同类型","field":"Type","type":"select"},
                               {"title":"合同名称","field":"Name"},
                               {"title":"编号位数","required":true,"field":"No","type":"number"}],
                              [{"title":"创建时间","field":"CreateDate","disabled":true},
                               {"title":"甲方(起草人)","field":"Creator","disabled":true},
                               {"dataKey":"enable","title":"是否启用","field":"Enable","type":"switch"}]],
                searchFormFileds: {"Name":"","Type":"","No":""},
                searchFormOptions: [[{"title":"合同名称","field":"Name","type":"text"},{"dataKey":"contract","title":"合同类型","field":"Type","type":"select"},{"title":"编号位数","field":"No","type":"text"}]],
                columns: [{field:'Id',title:'序号',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Name',title:'合同名称',type:'string',link:true,width:120,align:'left',sortable:true},
                       {field:'Type',title:'合同类型',type:'string',bind:{ key:'contract',data:[]},width:120,align:'left'},
                       {field:'No',title:'编号位数',type:'int',width:120,require:true,align:'left'},
                       {field:'CreateDate',title:'创建时间',type:'datetime',width:120,readonly:true,align:'left',sortable:true},
                       {field:'Creator',title:'甲方(起草人)',type:'string',width:120,readonly:true,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'AuditStatus',title:'审核状态',type:'int',bind:{ key:'audit',data:[]},width:120,require:true,align:'left'},
                       {field:'Auditor',title:'审核人',type:'string',width:120,align:'left'},
                       {field:'Content',title:'合同内容',type:'string',width:120,hidden:true,align:'left'},
                       {field:'CreateID',title:'创建人ID',type:'int',width:120,hidden:true,readonly:true,align:'left'},
                       {field:'Modifier',title:'最后修改人',type:'string',width:120,align:'left'},
                       {field:'ModifyDate',title:'最后修改时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'ModifyID',title:'最后修改人ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'DetailUrl',title:'合同静态页',type:'string',width:120,align:'left'},
                       {field:'AuditDate',title:'审核时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'AuditId',title:'审核人ID',type:'int',width:120,align:'left'}],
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
