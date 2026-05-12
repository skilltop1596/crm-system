<template>
  <div class="app-container" v-if="isLoggedIn && !isLoginPage">
    <div class="sidebar glass-sidebar">
      <div class="sidebar-header">
        <h1>CRM系统</h1>
        <span>业务管理平台</span>
      </div>
      <div class="sidebar-nav">
        <div class="nav-section">
          <div class="nav-section-title">仪表盘</div>
          <el-menu :default-active="activeMenu" :router="true">
            <el-menu-item index="/dashboard">
              <el-icon><Odometer /></el-icon>
              <span>仪表盘</span>
            </el-menu-item>
          </el-menu>
        </div>

        <div class="nav-section">
          <div class="nav-section-title">客户管理</div>
          <el-menu :default-active="activeMenu" :router="true">
            <el-menu-item index="/customer">
              <el-icon><User /></el-icon>
              <span>客户列表</span>
            </el-menu-item>
            <el-menu-item index="/follow-record">
              <el-icon><ChatDotRound /></el-icon>
              <span>跟进记录</span>
            </el-menu-item>
          </el-menu>
        </div>

        <div class="nav-section">
          <div class="nav-section-title">业务操作</div>
          <el-menu :default-active="activeMenu" :router="true">
            <el-menu-item index="/feedback">
              <el-icon><ChatLineSquare /></el-icon>
              <span>反馈管理</span>
            </el-menu-item>
            <el-menu-item index="/project">
              <el-icon><FolderOpened /></el-icon>
              <span>项目管理</span>
            </el-menu-item>
          </el-menu>
        </div>

        <div class="nav-section">
          <div class="nav-section-title">文档管理</div>
          <el-menu :default-active="activeMenu" :router="true">
            <el-menu-item index="/document">
              <el-icon><Document /></el-icon>
              <span>文档中心</span>
            </el-menu-item>
          </el-menu>
        </div>

        <div class="nav-section">
          <div class="nav-section-title">系统管理</div>
          <el-menu :default-active="activeMenu" :router="true">
            <el-menu-item index="/system/user">
              <el-icon><UserFilled /></el-icon>
              <span>用户管理</span>
            </el-menu-item>
            <el-menu-item index="/system/role">
              <el-icon><Avatar /></el-icon>
              <span>角色管理</span>
            </el-menu-item>
            <el-menu-item index="/system/permission">
              <el-icon><Key /></el-icon>
              <span>权限管理</span>
            </el-menu-item>
          </el-menu>
        </div>
      </div>
    </div>

    <div class="main-content">
      <div class="header glass-header">
        <div class="header-right">
          <div class="user-info">
            <div class="user-avatar">{{ userInfo.realName?.charAt(0) || 'A' }}</div>
            <span class="user-name">{{ userInfo.realName || 'Administrator' }}</span>
          </div>
          <el-button type="primary" @click="handleLogout" size="small">
            <el-icon><SwitchButton /></el-icon>
            退出登录
          </el-button>
        </div>
      </div>
      <div class="content-wrapper">
        <router-view />
      </div>
    </div>
  </div>
  <router-view v-else />
</template>

<script setup>
import { ref, computed, onMounted, watch, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Odometer, User, ChatDotRound, ChatLineSquare, FolderOpened, Document, UserFilled, Avatar, Key, SwitchButton } from '@element-plus/icons-vue'

const router = useRouter()
const route = useRoute()
const userInfo = ref({})

const isLoggedIn = computed(() => {
  return !!localStorage.getItem('token')
})

const isLoginPage = computed(() => {
  return route.path === '/login'
})

const activeMenu = computed(() => {
  return route.path
})

const handleLogout = () => {
  localStorage.removeItem('token')
  localStorage.removeItem('user')
  userInfo.value = {}
  router.push('/login')
}

const loadUserInfo = () => {
  const user = localStorage.getItem('user')
  if (user) {
    try {
      userInfo.value = JSON.parse(user)
    } catch (e) {
      userInfo.value = {}
    }
  } else {
    userInfo.value = {}
  }
}

onMounted(() => {
  loadUserInfo()
  router.afterEach(() => {
    nextTick(() => {
      loadUserInfo()
    })
  })
})

watch(() => route.path, () => {
  loadUserInfo()
})
</script>
