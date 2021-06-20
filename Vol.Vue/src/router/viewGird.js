let viewgird = [
    {
        name: 'sys_Log',
        path: '/Sys_Log',
        component: () => import('@/views/system/Sys_Log.vue')
    }
    , {
        path: '/Sys_User',
        name: 'Sys_User',
        component: () => import('@/views/system/Sys_User.vue')
    }, {
        path: '/Sys_Dictionary',
        name: 'Sys_Dictionary',
        component: () => import('@/views/system/Sys_Dictionary.vue')
    }, {
        path: '/Sys_Role',
        name: 'Sys_Role',
        component: () => import('@/views/system/Sys_Role.vue')
    }  ,{
        path: '/Sys_Role1',
        name: 'Sys_Role1',
        component: () => import('@/views/system/Sys_Role1.vue')
    }
    ,{
        path: '/Sys_DictionaryList',
        name: 'Sys_DictionaryList',
        component: () => import('@/views/system/Sys_DictionaryList.vue')
    }, {
        path: '/SellOrder',
        name: 'SellOrder',
        component: () => import('@/views/order/SellOrder.vue')
    }  ,{
        path: '/SellOrder2',
        name: 'SellOrder2',
        component: () => import('@/views/order/SellOrder2.vue')
    }    ,{
        path: '/SellOrder3',
        name: 'SellOrder3',
        component: () => import('@/views/order/SellOrder3.vue')
    }     ,{
      path: '/vSellOrderImg',
      name: 'vSellOrderImg',
      component: () => import('@/views/order/vSellOrderImg.vue')
      }     ,{
        path: '/App_Appointment',
        name: 'App_Appointment',
        component: () => import('@/views/order/App_Appointment.vue')
    }, {
        path: '/App_TransactionAvgPrice',
        name: 'App_TransactionAvgPrice',
        component: () => import('@/views/appmanager/App_TransactionAvgPrice.vue')
    }, {
        path: '/App_Expert',
        name: 'App_Expert',
        component: () => import('@/views/appmanager/App_Expert.vue')
    }   ,{
        path: '/App_Expert2',
        name: 'App_Expert2',
        component: () => import('@/views/appmanager/App_Expert2.vue')
    }     ,{
        path: '/App_Transaction',
        name: 'App_Transaction',
        component: () => import('@/views/appmanager/App_Transaction.vue')
    }    ,{
        path: '/App_Transaction2',
        name: 'App_Transaction2',
        component: () => import('@/views/appmanager/App_Transaction2.vue')
    }     ,{
        path: '/App_ReportPrice',
        name: 'App_ReportPrice',
        component: () => import('@/views/appmanager/App_ReportPrice.vue')
    }, {
        path: '/App_News',
        name: 'App_News',
        component: () => import('@/views/appmanager/App_News.vue')
    }, {
        path: '/App_NewsEditor',
        name: 'App_NewsEditor',
        component: () => import('@/views/appmanager/App_NewsEditor.vue')
    }
    , {
        path: '/App_Contract_Made',
        name: 'App_Contract_Made',
        component: () => import('@/views/appmanager/App_Contract_Made.vue')
    }, {
        path: '/Contract_Made',
        name: 'Contract_Made',
        component: () => import('@/views/appmanager/contract/Contract_Made.vue')
    }, {
        path: '/Contract_Template',
        name: 'Contract_Template',
        component: () => import('@/views/appmanager/contract/Contract_Template.vue')
    }, {
        path: '/Contract_SignedDetails',
        name: 'Contract_SignedDetails',
        component: () => import('@/views/appmanager/contract/Contract_SignedDetails.vue')
    }, {
        path: '/Game_Launch',
        name: 'Game_Launch',
        component: () => import('@/views/appmanager/Game/Game_Launch.vue')
    }, {
        path: '/Game_Launch_Settings',
        name: 'Game_Launch_Settings',
        component: () => import('@/views/appmanager/Game/Game_Launch_Settings.vue')
    }, {
        path: '/Game_Purchase',
        name: 'Game_Purchase',
        component: () => import('@/views/appmanager/Game/Game_Purchase.vue')
    }, {
        path: '/Game_Currency_Record',
        name: 'Game_Currency_Record',
        component: () => import('@/views/appmanager/Game/Game_Currency_Record.vue')
    }, {
        path: '/Game_Currency',
        name: 'Game_Currency',
        component: () => import('@/views/appmanager/Game/Game_Currency.vue')
    }

]
export default viewgird
