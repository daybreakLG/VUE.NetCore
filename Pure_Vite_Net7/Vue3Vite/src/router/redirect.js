let redirect = [
  {
    path: '/404',
    name: '404',
    component: () => import('@/components/redirect/404.vue'),
    meta: {
      anonymous: true
    }
  },
  {
    path: '/401',
    name: '401',
    component: () => import('@/components/redirect/401.vue')
  },
  {
    path: '/coding',
    name: 'coding',
    component: () => import('@/components/redirect/coding.vue')
  },
  {
    path: '/message',
    name: 'message',
    component: () => import('@/components/redirect/Message.vue')
  }
]
export default redirect
