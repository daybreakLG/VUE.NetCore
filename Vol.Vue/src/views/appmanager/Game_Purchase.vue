<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Purchase.js此处编写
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
    import extend from "@/extension/appmanager/Game_Purchase.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'PurchaseId',
                    footer: "Foots",
                    cnName: '购买记录',
                    name: 'Game_Purchase',
                    url: "/Game_Purchase/",
                    sortName: "PurchaseId"
                },
                extend: extend,
                editFormFileds: {"PurchasesNumber":"","UnitPrice":"","Area":"","Creator":"","CreateDate":""},
                editFormOptions: [[{"title":"购买单元数","field":"PurchasesNumber","type":"number"}],
                              [{"title":"单价","field":"UnitPrice","type":"decimal"}],
                              [{"title":"地区","field":"Area"}],
                              [{"title":"购买人","field":"Creator"}],
                              [{"title":"购买时间","field":"CreateDate","type":"date"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'PurchaseId',title:'PurchaseId',type:'bigint',width:90,hidden:true,readonly:true,require:true,align:'left'},
                       {field:'LaunchId',title:'LaunchId',type:'bigint',width:90,align:'left',sortable:true},
                       {field:'PurchasesNumber',title:'购买单元数',type:'decimal',width:90,align:'left'},
                       {field:'UnitPrice',title:'单价',type:'decimal',width:90,align:'left'},
                       {field:'Area',title:'地区',type:'string',width:90,align:'left'},
                       {field:'CreateID',title:'购买人Id',type:'int',width:80,hidden:true,require:true,align:'left'},
                       {field:'CreateDate',title:'购买时间',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Creator',title:'购买人',type:'string',width:130,align:'left'},
                       {field:'ModifyDate',title:'ModifyDate',type:'datetime',width:90,align:'left',sortable:true},
                       {field:'Modifier',title:'Modifier',type:'string',width:130,align:'left'},
                       {field:'ModifyID',title:'修改时间',type:'datetime',width:80,hidden:true,align:'left',sortable:true}],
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
