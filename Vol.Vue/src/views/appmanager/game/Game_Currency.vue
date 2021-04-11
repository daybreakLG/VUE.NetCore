<!--
*Author：jxx
 *Contact：283591387@qq.com
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *业务请在@/extension/appmanager/Game_Currency.js此处编写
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
    import extend from "@/extension/appmanager/game/Game_Currency.js";
    import ViewGrid from "@/components/basic/ViewGrid.vue";
    var vueParam = {
        components: {
            ViewGrid
        },
        data() {
            return {
                table: {
                    key: 'CurrencyId',
                    footer: "Foots",
                    cnName: '个人农币',
                    name: 'Game_Currency',
                    url: "/Game_Currency/",
                    sortName: "CurrencyId"
                },
                extend: extend,
                editFormFileds: {"UserId":""},
                editFormOptions: [[{"title":"用户名","field":"UserId","type":"number"}]],
                searchFormFileds: {},
                searchFormOptions: [],
                columns: [{field:'CurrencyId',title:'CurrencyId',type:'int',width:120,hidden:true,require:true,align:'left'},
                       {field:'UserId',title:'用户名',type:'int',width:120,align:'left',sortable:true},
                       {field:'Wallet',title:'农币金额',type:'decimal',width:120,align:'left'}],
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
