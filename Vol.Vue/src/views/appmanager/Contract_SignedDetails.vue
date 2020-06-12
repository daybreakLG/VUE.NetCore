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
                editFormFileds: {"Payment":"","Enable":"","LiaisonMain":"","Mobile":"","Address":"","BankAccount":"","OpeningBank":"","SignatureUrl":""},
                editFormOptions: [[{"dataKey":"enable","title":"付款方","field":"Payment","type":"select"},
                               {"dataKey":"enable","title":"是否有效","field":"Enable","type":"select"}],
                              [{"title":"联系人","field":"LiaisonMain","type":"text"}],
                              [{"title":"联系电话","field":"Mobile","type":"number"},
                               {"title":"地址","field":"Address","type":"text"}],
                              [{"title":"账户","field":"BankAccount","type":"text"},
                               {"title":"开户行","field":"OpeningBank","type":"text"}],
                              [{"title":"签名图片","field":"SignatureUrl","type":"img"}]],
                searchFormFileds: {"LiaisonMain":""},
                searchFormOptions: [[{"title":"联系人","field":"LiaisonMain","type":"text"}]],
                columns: [{field:'Payment',title:'付款方',type:'sbyte',bind:{ key:'enable',data:[]},width:120,align:'left',sortable:true},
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
                       {field:'Contract_Id',title:'Contract_Id',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'SignatoryDate',title:'签署时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'SignatoryID',title:'甲方ID',type:'int',width:120,align:'left'},
                       {field:'SignatoryBy',title:'签署方名称',type:'string',width:120,align:'left'},
                       {field:'SideBy',title:'签订方(甲.乙)',type:'int',width:120,align:'left'}],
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
