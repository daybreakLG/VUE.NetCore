let bible = [
    {
        path: '/bible_classification',
        name: 'bible_classification',
        component: () => import('@/views/appmanager/bible/Bible_Classification.vue')
    }, {
        path: '/Bible_LaunchPage',
        name: 'Bible_LaunchPage',
        component: () => import('@/views/appmanager/bible/Bible_LaunchPage.vue')
    }, {
        path: '/Bible_Topic',
        name: 'Bible_Topic',
        component: () => import('@/views/appmanager/bible/Bible_Topic.vue')
    }, {
        path: '/Bible_Video',
        name: 'Bible_Video',
        component: () => import('@/views/appmanager/bible/Bible_Video.vue')
    }, {
        path: '/Bible_Sponsor_Record',
        name: 'Bible_Sponsor_Record',
        component: () => import('@/views/appmanager/bible/Bible_Sponsor_Record.vue')
    }, {
        path: '/Bible_Sponsor_Topic',
        name: 'Bible_Sponsor_Topic',
        component: () => import('@/views/appmanager/bible/Bible_Sponsor_Topic.vue')
    }, {
        path: '/bible_task',
        name: 'bible_task',
        meta: {
            keepAlive: false // 不需要被缓存
        },
        component: () => import('@/views/appmanager/bible/Bible_Resource.vue')
    }, {
        path: '/bible_questions',
        name: 'bible_questions',
        meta: {
            keepAlive: false // 不需要被缓存
        },
        component: () => import('@/views/appmanager/bible/Bible_Resource.vue')
    } ,{
        path: '/Bible_Livestreaming',
        name: 'Bible_Livestreaming',
        meta: {
            keepAlive: false // 不需要被缓存
        },
        component: () => import('@/views/appmanager/bible/Bible_Livestreaming.vue')
    }

]
export default bible
