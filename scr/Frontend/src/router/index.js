import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    redirect: '/dashboard'
  },
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/Login.vue')
  },
  {
    path: '/dashboard',
    name: 'Dashboard',
    component: () => import('../views/Dashboard.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/customer',
    name: 'Customer',
    component: () => import('../views/customer/CustomerList.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/customer/add',
    name: 'CustomerAdd',
    component: () => import('../views/customer/CustomerAdd.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/customer/edit/:id',
    name: 'CustomerEdit',
    component: () => import('../views/customer/CustomerEdit.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/customer/detail/:id',
    name: 'CustomerDetail',
    component: () => import('../views/customer/CustomerDetail.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/follow-record',
    name: 'FollowRecord',
    component: () => import('../views/customer/FollowRecord.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/feedback',
    name: 'Feedback',
    component: () => import('../views/feedback/FeedbackList.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/feedback/add',
    name: 'FeedbackAdd',
    component: () => import('../views/feedback/FeedbackAdd.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/feedback/detail/:id',
    name: 'FeedbackDetail',
    component: () => import('../views/feedback/FeedbackDetail.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/project',
    name: 'Project',
    component: () => import('../views/project/ProjectList.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/project/add',
    name: 'ProjectAdd',
    component: () => import('../views/project/ProjectAdd.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/project/detail/:id',
    name: 'ProjectDetail',
    component: () => import('../views/project/ProjectDetail.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/document',
    name: 'Document',
    component: () => import('../views/document/DocumentList.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/document/upload',
    name: 'DocumentUpload',
    component: () => import('../views/document/DocumentUpload.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/document/detail/:id',
    name: 'DocumentDetail',
    component: () => import('../views/document/DocumentDetail.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/system/user',
    name: 'User',
    component: () => import('../views/system/User.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/system/role',
    name: 'Role',
    component: () => import('../views/system/Role.vue'),
    meta: { requireAuth: true }
  },
  {
    path: '/system/permission',
    name: 'Permission',
    component: () => import('../views/system/Permission.vue'),
    meta: { requireAuth: true }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('token')
  if (to.meta.requireAuth && !token) {
    next('/login')
  } else {
    next()
  }
})

export default router