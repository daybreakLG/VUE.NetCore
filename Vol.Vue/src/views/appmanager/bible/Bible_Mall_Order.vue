<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Mall_Order.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Mall_Order.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'MallOrderId',
                    footer: "Foots",
                    cnName: '赞助明细',
                    name: 'bible/Bible_Mall_Order',
                    url: "/Bible_Mall_Order/",
                    sortName: "MallOrderId"
                },
                extend: extend,
                editFormFields: {},
                editFormOptions: [],
                searchFormFields: {"Creator":""},
                searchFormOptions: [[{"title":"发起人","field":"Creator","type":"like"}]],
                columns: [{field:'CreateDate',title:'发起时间',type:'datetime',width:90,hidden:true,require:true,align:'left',sortable:true},
                       {field:'Creator',title:'发起人',type:'string',width:130,align:'left',sortable:true}, 
                       {field:'AffiliateId',title:'推广编码',type:'bigint',width:120,hidden:true,require:true,align:'left'},
                       {field:'TransactionNo',title:'第三方支付交易号',type:'string',width:120,hidden:true,align:'left'},
                       {field:'UnitPrice',title:'单价',type:'decimal',width:120,hidden:true,require:true,align:'left'},
                       {field:'UserId',title:'用户',type:'bigint',width:120,require:true,align:'left'},
                       {field:'OrderTotal',title:'金额',type:'decimal',width:120,require:true,align:'left'},
                       {field:'Quantity',title:'数量',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'ProductName',title:'商品名称',type:'string',width:120,hidden:true,align:'left'},
                       {field:'ProductId',title:'商品ID',type:'bigint',width:120,hidden:true,require:true,align:'left'},
                       {field:'ModifyDate',title:'修改时间',type:'datetime',width:120,hidden:true,require:true,align:'left',sortable:true},
                       {field:'Enable',title:'是否有效',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'OrderNo',title:'排序',type:'bigint',width:120,hidden:true,require:true,align:'left'},
                       {field:'PaymentTime',title:'支付时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'MallOrderId',title:'主键',type:'bigint',width:120,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Modifier',title:'修改人',type:'string',width:120,hidden:true,align:'left'},
                        {field:'Remark',title:'备注',type:'string',width:120,align:'left'},
                       {field:'Category',title:'分类(1.商户A 2.商户B 3.商户C)',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'Source',title:'订单来源(1 安卓* 2 苹果)',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'PaymentType',title:'支付渠道(1 微信 * 2 支付宝)',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'Status',title:'状态(0.未支付 1.已取消 2.已付款)',type:'int',width:120,hidden:true,require:true,align:'left'}],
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
