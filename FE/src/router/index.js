import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import HomeView from '@/views/Home/HomeView.vue'

const router = createRouter({
  history: createWebHistory(),
  // sang trang mới thì cuộn lên đầu
  scrollBehavior: () => ({ top: 0 }),
  // meta.auth: phải đăng nhập, meta.roles: chỉ vai trò này được vào
  // meta.guest: chỉ khi chưa đăng nhập, meta.blank: trang không có menu và chân trang
  routes: [
    { path: '/', component: HomeView },
    { path: '/login', component: () => import('@/views/Login/LoginView.vue'), meta: { blank: true, guest: true } },
    { path: '/dashboard', component: () => import('@/views/Dashboard/DashboardView.vue'), meta: { auth: true, roles: ['Admin', 'Specialist'] } },
    { path: '/profile', component: () => import('@/views/Profile/ProfileView.vue'), meta: { auth: true } },
    { path: '/services', component: () => import('@/views/Services/ServicesView.vue') },
    { path: '/specialists', component: () => import('@/views/Specialists/SpecialistsView.vue') },
    { path: '/specialists/:id', component: () => import('@/views/SpecialistDetail/SpecialistDetailView.vue') },
    { path: '/programs/:id', component: () => import('@/views/ProgramDetail/ProgramDetailView.vue') },
    { path: '/register', component: () => import('@/views/Register/RegisterView.vue'), meta: { blank: true, guest: true } },
    { path: '/children', component: () => import('@/views/Children/ChildrenView.vue'), meta: { auth: true } },
    { path: '/children/:id', component: () => import('@/views/ChildDetail/ChildDetailView.vue'), meta: { auth: true } },
    { path: '/appointments', component: () => import('@/views/Appointments/AppointmentsView.vue'), meta: { auth: true } },
    { path: '/programs', component: () => import('@/views/Programs/ProgramsView.vue'), meta: { auth: true, roles: ['Admin'] } },
    { path: '/users', component: () => import('@/views/Users/UsersView.vue'), meta: { auth: true, roles: ['Admin'] } },
  ],
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (to.meta.guest && auth.isLoggedIn) return auth.role === 'Parent' ? '/children' : '/dashboard'
  if (to.meta.auth && !auth.isLoggedIn) return '/login'
  if (to.meta.roles && !to.meta.roles.includes(auth.role)) return '/'
})

export default router
