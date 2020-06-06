let viewgird = [
    {
        path: '/Sys_Log',
        name: 'sys_Log',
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
    }
    , {
        path: '/Sys_DictionaryList',
        name: 'Sys_DictionaryList',
        component: () => import('@/views/system/Sys_DictionaryList.vue')
    } 
    , {
        path: '/App_Contract_Made',
        name: 'App_Contract_Made',
        component: () => import('@/views/appmanager/App_Contract_Made.vue')
    }, {
        path: '/Contract_Made',
        name: 'Contract_Made',
        component: () => import('@/views/appmanager/Contract_Made.vue')
    }, {
        path: '/Contract_Template',
        name: 'Contract_Template',
        component: () => import('@/views/appmanager/Contract_Template.vue')
    }
    , {
        path: '/Contract_SignedDetails',
        name: 'Contract_SignedDetails',
        component: () => import('@/views/appmanager/Contract_SignedDetails.vue')
    }

]
export default viewgird
