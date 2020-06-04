<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/App_Contract_Made.js此处编写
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
    import extend from "@/extension/appmanager/App_Contract_Made.js";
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
                    cnName: '签订合同管理',
                    name: 'App_Contract_Made',
                    url: "/App_Contract_Made/",
                    sortName: "MadeNo"
                },
                extend: extend,
                editFormFileds: {"MadeNo":"","Name":"","Type":"","Creator":"","Auditor":""},
                editFormOptions: [[{"title":"签订合同编号","required":true,"field":"MadeNo","type":"text"},
                               {"title":"合同名称","field":"Name","type":"text"},
                               {"dataKey":"contract","title":"合同类别","field":"Type","type":"select"}],
                              [{"title":"甲方","field":"Creator","type":"text"},
                               {"title":"乙方","field":"Auditor","type":"text"}]],
                searchFormFileds: {"MadeNo":"","Name":"","Type":"","AuditStatus":""},
                searchFormOptions: [[{"title":"签订合同编号","field":"MadeNo","type":"text"},{"title":"合同名称","field":"Name","type":"text"},{"dataKey":"contract","title":"合同类别","field":"Type","type":"switch"},{"dataKey":"signed","title":"签订状态","field":"AuditStatus","type":"switch"}]],
                columns: [{field:'Id',title:'Id',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'MadeNo',title:'签订合同编号',type:'string',link:true,width:120,require:true,align:'left',sortable:true},
                       {field:'Name',title:'合同名称',type:'string',width:120,align:'left'},
                       {field:'Type',title:'合同类别',type:'int',bind:{ key:'contract',data:[]},width:120,align:'left'},
                       {field:'Creator',title:'甲方',type:'string',width:120,align:'left'},
                       {field:'Auditor',title:'乙方',type:'string',width:120,align:'left'},
                       {field:'Money',title:'金额',type:'decimal',width:120,require:true,align:'left'},
                       {field:'AuditStatus',title:'签订状态',type:'int',bind:{ key:'signed',data:[]},width:120,require:true,align:'left'},
                       {field:'CreatorDetailUrl',title:'甲方签订(签名图片)',type:'string',width:120,align:'left'},
                       {field:'AuditorDetailUrl',title:'乙方签订(签名图片)',type:'string',width:120,align:'left'},
                       {field:'Payer',title:'付款人',type:'string',width:120,require:true,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',width:120,align:'left'},
                       {field:'AuditId',title:'签订人ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'AuditDate',title:'签订时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'ModifyID',title:'最后修改人ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'ModifyDate',title:'最新后修改时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'PayerId',title:'付款人ID',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'Modifier',title:'最后修改人',type:'string',width:120,align:'left'},
                       {field:'CreateID',title:'甲方ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'CreateDate',title:'起草时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'Content',title:'合同内容',type:'string',width:120,hidden:true,align:'left'}],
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
