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
    }

]
export default bible
