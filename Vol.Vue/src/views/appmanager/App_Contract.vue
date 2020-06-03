<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/App_Contract.js此处编写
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
    import extend from "@/extension/appmanager/App_Contract.js";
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
                    cnName: '合同管理',
                    name: 'App_Contract',
                    url: "/App_Contract/",
                    sortName: "AuditDate"
                },
                extend: extend,
                editFormFileds: {"No":"","Name":"","Type":"","Money":"","CreateDate":"","Creator":"","AuditDate":"","Auditor":"","Enable":"","AuditStatus":""},
                editFormOptions: [[{"title":"合同编号","required":true,"field":"No"},
                               {"title":"合同名称","field":"Name"}],
                              [{"dataKey":"contract","title":"合同类型","field":"Type","type":"select"},
                               {"title":"金额","required":true,"field":"Money","type":"decimal"}],
                              [{"title":"创建时间","field":"CreateDate","disabled":true},
                               {"title":"甲方(起草人)","field":"Creator","disabled":true}],
                              [{"title":"签订时间","field":"AuditDate","disabled":true},
                               {"title":"乙方(签订人)","field":"Auditor","disabled":true}],
                              [{"dataKey":"enable","title":"是否启用","field":"Enable","type":"switch"},
                               {"dataKey":"signed","title":"签订状态","required":true,"field":"AuditStatus","disabled":true,"type":"switch"}]],
                searchFormFileds: {"No":"","Name":"","Type":""},
                searchFormOptions: [[{"title":"合同编号","field":"No","type":"text"},{"title":"合同名称","field":"Name","type":"text"},{"dataKey":"contract","title":"合同类型","field":"Type","type":"select"}]],
                columns: [{field:'Id',title:'序号',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'No',title:'合同编号',type:'string',link:true,width:120,require:true,align:'left',sortable:true},
                       {field:'Name',title:'合同名称',type:'string',width:120,align:'left'},
                       {field:'Type',title:'合同类型',type:'int',bind:{ key:'contract',data:[]},width:120,align:'left'},
                       {field:'Content',title:'合同内容',type:'string',width:120,hidden:true,align:'left'},
                       {field:'CreateDate',title:'创建时间',type:'datetime',width:120,readonly:true,align:'left',sortable:true},
                       {field:'CreateID',title:'创建人ID',type:'int',width:120,hidden:true,readonly:true,align:'left'},
                       {field:'Creator',title:'甲方(起草人)',type:'string',width:120,readonly:true,align:'left'},
                       {field:'Modifier',title:'最后修改人',type:'string',width:120,align:'left'},
                       {field:'ModifyDate',title:'最后修改时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'ModifyID',title:'最后修改人ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'Enable',title:'是否启用',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'AuditDate',title:'签订时间',type:'datetime',width:120,readonly:true,align:'left',sortable:true},
                       {field:'AuditId',title:'签订人ID',type:'int',width:120,hidden:true,readonly:true,align:'left'},
                       {field:'AuditStatus',title:'签订状态',type:'int',bind:{ key:'signed',data:[]},width:120,readonly:true,require:true,align:'left'},
                       {field:'Auditor',title:'乙方(签订人)',type:'string',width:120,readonly:true,align:'left'},
                       {field:'Money',title:'金额',type:'decimal',width:120,require:true,align:'left'},
                       {field:'DetailUrl',title:'DetailUrl',type:'string',width:120,hidden:true,readonly:true,align:'left'}],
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
