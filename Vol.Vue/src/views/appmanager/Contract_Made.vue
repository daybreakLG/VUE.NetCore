<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Contract_Made.js此处编写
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
    import extend from "@/extension/appmanager/Contract_Made.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'Contract_Id',
                    footer: "Foots",
                    cnName: '签订合同管理',
                    name: 'Contract_Made',
                    url: "/Contract_Made/",
                    sortName: "Contract_Id"
                },
                extend: extend,
                editFormFileds: {"MadeNo":"","Name":"","Type":"","Enable":"","Contract_Id":"","TypeName":""},
                editFormOptions: [[{"dataKey":"contract","title":"合同类别","field":"Type","type":"select"},
                               {"title":"合同名称","field":"Name","type":"text"},
                               {"title":"签订编号","required":true,"field":"MadeNo","disabled":true,"type":"text"},
                               {"dataKey":"enable","title":"是否有效","field":"Enable","type":"switch"}],
                              [{"title":"","required":true,"field":"Contract_Id","disabled":true,"type":"number"},
                               {"title":"","field":"TypeName"}]],
                searchFormFileds: {"MadeNo":"","Name":"","Type":""},
                searchFormOptions: [[{"title":"签订编号","field":"MadeNo","type":"text"},{"title":"合同名称","field":"Name","type":"text"},{"dataKey":"contract","title":"合同类别","field":"Type","type":"select"}]],
                columns: [{field:'MadeNo',title:'签订编号',type:'string',link:true,width:120,readonly:true,require:true,align:'left',sortable:true},
                       {field:'Name',title:'合同名称',type:'string',width:120,align:'left'},
                       {field:'Type',title:'合同类别',type:'string',bind:{ key:'contract',data:[]},width:120,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'Content',title:'合同内容',type:'string',width:120,hidden:true,align:'left'},
                       {field:'Contract_Id',title:'Contract_Id',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'TypeName',title:'TypeName',type:'string',width:120,hidden:true,align:'left'},
                       {field:'CreateDate',title:'创建人时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'CreateID',title:'创建人',type:'int',width:120,hidden:true,align:'left'},
                       {field:'Creator',title:'创建者',type:'string',width:120,align:'left'},
                       {field:'Money',title:'Money',type:'decimal',width:120,align:'left'}],
                detail: {
                    cnName:"合同明细",
                    columns: [{field:'Payment',title:'付款方',type:'sbyte',bind:{ key:'enable',data:[]},width:120,edit:{type:'select'},align:'left',sortable:true},
                       {field:'LiaisonMain',title:'联系人',type:'string',width:120,edit:{type:'text'},align:'left'},
                       {field:'Mobile',title:'联系电话',type:'string',width:120,edit:{type:'number'},align:'left'},
                       {field:'Address',title:'地址',type:'string',width:120,edit:{type:'text'},align:'left'},
                       {field:'BankAccount',title:'账户',type:'bigint',width:120,edit:{type:'text'},align:'left'},
                       {field:'OpeningBank',title:'开户行',type:'string',width:120,edit:{type:'text'},align:'left'},
                       {field:'SignatureUrl',title:'签名图片',type:'img',width:120,edit:{type:'img'},align:'left'},
                       {field:'PayerId',title:'付款人ID',type:'int',width:120,align:'left'},
                       {field:'Payer',title:'付款人',type:'string',width:120,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,edit:{type:'select'},align:'left'},
                       {field:'SignatureStatus',title:'签订状态',type:'int',bind:{ key:'signed',data:[]},width:120,align:'left'},
                       {field:'Made_Id',title:'Made_Id',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Contract_Id',title:'Contract_Id',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'SideBy',title:'签订方(甲.乙)',type:'int',width:120,edit:{type:'text'},align:'left'},
                       {field:'SignatoryDate',title:'签署时间',type:'datetime',width:120,edit:{type:'date'},align:'left',sortable:true},
                       {field:'SignatoryID',title:'甲方ID',type:'int',width:120,hidden:true,edit:{type:'text'},align:'left'},
                       {field:'SignatoryBy',title:'签署方名称',type:'string',width:120,edit:{type:''},align:'left'}],
                    sortName: "CreateDate",
                    key:"Made_Id"
                }
            };
        }
    };
    export default vueParam;
</script>
