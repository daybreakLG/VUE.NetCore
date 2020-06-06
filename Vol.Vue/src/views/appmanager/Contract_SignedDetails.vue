<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Contract_SignedDetails.js此处编写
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
    import extend from "@/extension/appmanager/Contract_SignedDetails.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'Made_Id',
                    footer: "Foots",
                    cnName: '合同明细',
                    name: 'Contract_SignedDetails',
                    url: "/Contract_SignedDetails/",
                    sortName: "CreateDate"
                },
                extend: extend,
                editFormFileds: {"Signedbyd":"","Payment":"","Enable":"","Creator":"","LiaisonMain":"","Mobile":"","Address":"","BankAccount":"","OpeningBank":"","SignatureUrl":""},
                editFormOptions: [[{"dataKey":"signedtype","title":"签订方","field":"Signedbyd","type":"select"}],
                              [{"dataKey":"enable","title":"付款方","field":"Payment","type":"select"},
                               {"dataKey":"enable","title":"是否有效","field":"Enable","type":"select"}],
                              [{"title":"签署人","field":"Creator","type":"text"},
                               {"title":"联系人","field":"LiaisonMain","type":"text"}],
                              [{"title":"联系电话","field":"Mobile","type":"number"},
                               {"title":"地址","field":"Address","type":"text"}],
                              [{"title":"账户","field":"BankAccount","type":"text"},
                               {"title":"开户行","field":"OpeningBank","type":"text"}],
                              [{"title":"签名图片","field":"SignatureUrl","type":"img"}]],
                searchFormFileds: {"Signedbyd":"","Creator":"","LiaisonMain":""},
                searchFormOptions: [[{"dataKey":"signedtype","title":"签订方","field":"Signedbyd","type":"select"},{"title":"签署人","field":"Creator","type":"text"},{"title":"联系人","field":"LiaisonMain","type":"text"}]],
                columns: [{field:'Signedbyd',title:'签订方',type:'int',bind:{ key:'signedtype',data:[]},width:120,align:'left',sortable:true},
                       {field:'Payment',title:'付款方',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'Creator',title:'签署人',type:'string',width:120,align:'left'},
                       {field:'CreateDate',title:'签署时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'CreateID',title:'甲方ID',type:'int',width:120,hidden:true,align:'left'},
                       {field:'LiaisonMain',title:'联系人',type:'string',width:120,align:'left'},
                       {field:'Mobile',title:'联系电话',type:'string',width:120,align:'left'},
                       {field:'Address',title:'地址',type:'string',width:120,align:'left'},
                       {field:'BankAccount',title:'账户',type:'bigint',width:120,align:'left'},
                       {field:'OpeningBank',title:'开户行',type:'string',width:120,align:'left'},
                       {field:'SignatureUrl',title:'签名图片',type:'img',width:120,align:'left'},
                       {field:'PayerId',title:'付款人ID',type:'int',width:120,align:'left'},
                       {field:'Payer',title:'付款人',type:'string',width:120,align:'left'},
                       {field:'Enable',title:'是否有效',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left'},
                       {field:'SignatureStatus',title:'签订状态',type:'int',bind:{ key:'signed',data:[]},width:120,align:'left'},
                       {field:'Made_Id',title:'Made_Id',type:'int',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Contract_Id',title:'Contract_Id',type:'int',width:120,hidden:true,require:true,align:'left'}],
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
