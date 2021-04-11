<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/bible/Bible_Sponsor_Record.js此处编写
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
    import extend from "@/extension/appmanager/bible/Bible_Sponsor_Record.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'RecordId',
                    footer: "Foots",
                    cnName: '赞助明细',
                    name: 'bible/Bible_Sponsor_Record',
                    url: "/Bible_Sponsor_Record/",
                    sortName: "RecordId"
                },
                extend: extend,
                editFormFields: {},
                editFormOptions: [],
                searchFormFields: {},
                searchFormOptions: [],
                columns: [{field:'RecordId',title:'RecordId',type:'int',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'Currency',title:'赞赏金额',type:'decimal',width:90,align:'left',sortable:true},
                       {field:'Description',title:'留言',type:'string',width:220,align:'left'},
                       {field:'CreateDate',title:'发起时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'发起人',type:'string',width:130,align:'left'},
                       {field:'CreateID',title:'发起人',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'OrderId',title:'订单号',type:'string',width:120,hidden:true,align:'left'},
                       {field:'BuyerId',title:'支付人id',type:'bigint',width:120,hidden:true,align:'left'},
                       {field:'Buyer',title:'支付人名字',type:'string',width:120,align:'left'},
                       {field:'PayDate',title:'支付时间',type:'datetime',width:120,align:'left',sortable:true},
                       {field:'PayType',title:'支付方式 1 支付宝 2 微信',type:'int',width:120,hidden:true,align:'left'},
                       {field:'OpenType',title:'开通方式：1 代理开通 2 用户开通 ',type:'int',width:120,hidden:true,align:'left'}],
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
