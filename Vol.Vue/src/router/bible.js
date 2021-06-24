let bible = [
    // {
    //     name: 'topic_classification',
    //     path: '/classification/:Type',
    //     component: () => import('@/views/appmanager/bible/Bible_Classification.vue')
    // }, 
    //classification
    {
        name: 'bible_classification',
        path: '/bible_classification/:Type',
        component: () => import('@/views/appmanager/bible/Bible_Classification.vue')
    }, 
    {
        name: 'bible_resource',
        path: '/bible_resource/:ResourseType',
        meta: {
            anonymous: false
        },
        component: () => import('@/views/appmanager/bible/Bible_Resource.vue')
    }, 
    {
        name: 'bible_launchpage',
        path: '/Bible_LaunchPage',
        component: () => import('@/views/appmanager/bible/Bible_LaunchPage.vue')
    }, {

        name: 'bible_topic', 
        path: '/Bible_Topic',
        component: () => import('@/views/appmanager/bible/Bible_Topic.vue')
    }, {

        name: 'bible_video',
         path: '/Bible_Video',
        component: () => import('@/views/appmanager/bible/Bible_Video.vue')
    }, {

        name: 'bible_mall_order', 
        path: '/bible_mall_order',
        component: () => import('@/views/appmanager/bible/bible_mall_order.vue')
    }, 
    {

        name: 'bible_sponsor_record', 
        path: '/Bible_Sponsor_Record',
        component: () => import('@/views/appmanager/bible/Bible_Sponsor_Record.vue')
    }, 
    {

        name: 'bible_sponsor_topic', 
        path: '/Bible_Sponsor_Topic',
        component: () => import('@/views/appmanager/bible/Bible_Sponsor_Topic.vue')
    }, {

        name: 'bible_livestreaming',
        path: '/Bible_Livestreaming',
        // meta: {
        //     keepAlive: false // 不需要被缓存
        // },
        component: () => import('@/views/appmanager/bible/Bible_Livestreaming.vue')
    }
    // {
    //     name: 'task',
    //     path: '/task/:ResourseType',
    //     meta: {
    //         anonymous: false
    //       },
    //     component: () => import('@/views/appmanager/bible/Bible_Resource.vue')
    // }, 
  
]

export default bible 

