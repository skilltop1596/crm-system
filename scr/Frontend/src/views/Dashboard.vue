<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">仪表盘</h1>
        <p class="page-subtitle">欢迎来到CRM系统概览</p>
      </div>
    </div>

    <div class="stat-cards">
      <div class="stat-card glass-card">
        <div class="stat-icon primary">
          <el-icon :size="28"><User /></el-icon>
        </div>
        <div class="stat-info">
          <h3>{{ stats.customerCount }}</h3>
          <p>客户</p>
        </div>
      </div>

      <div class="stat-card glass-card">
        <div class="stat-icon success">
        <el-icon :size="28"><ChatDotRound /></el-icon>
      </div>
        <div class="stat-info">
          <h3>{{ stats.feedbackCount }}</h3>
          <p>反馈</p>
        </div>
      </div>

      <div class="stat-card glass-card">
        <div class="stat-icon warning">
        <el-icon :size="28"><FolderOpened /></el-icon>
      </div>
        <div class="stat-info">
          <h3>{{ stats.projectCount }}</h3>
          <p>项目</p>
        </div>
      </div>

      <div class="stat-card glass-card">
        <div class="stat-icon danger">
        <el-icon :size="28"><Document /></el-icon>
      </div>
        <div class="stat-info">
          <h3>{{ stats.documentCount }}</h3>
          <p>文档</p>
        </div>
      </div>
    </div>

    <el-row :gutter="20">
      <el-col :span="12">
        <div class="chart-card glass-card">
          <h3 class="chart-title">最近反馈</h3>
          <el-table :data="recentFeedbacks" style="width: 100%" size="small">
            <el-table-column prop="feedbackNo" label="反馈编号" width="100" />
            <el-table-column prop="feedbackType" label="类型" width="100" />
            <el-table-column prop="status" label="状态">
              <template #default="scope">
                <el-tag :type="getStatusType(scope.row.status)" size="small">
                  {{ getStatusText(scope.row.status) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" />
          </el-table>
        </div>
      </el-col>

      <el-col :span="12">
        <div class="chart-card glass-card">
          <h3 class="chart-title">最近项目</h3>
          <el-table :data="recentProjects" style="width: 100%" size="small">
            <el-table-column prop="projectNo" label="项目编号" width="100" />
            <el-table-column prop="projectName" label="项目名称" />
            <el-table-column prop="status" label="状态">
              <template #default="scope">
                <el-tag :type="getStatusType(scope.row.status)" size="small">
                  {{ getStatusText(scope.row.status) }}
                </el-tag>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { User, ChatDotRound, FolderOpened, Document } from '@element-plus/icons-vue'
import { getCustomers } from '../api/customer'
import { getFeedbacks } from '../api/feedback'
import { getProjects } from '../api/project'
import { getDocuments } from '../api/document'

const stats = ref({
  customerCount: 0,
  feedbackCount: 0,
  projectCount: 0,
  documentCount: 0
})

const recentFeedbacks = ref([])
const recentProjects = ref([])

const getStatusType = (status) => {
  const map = {
    'Active': 'success',
    'Planning': 'info',
    'InProgress': 'warning',
    'Completed': 'success',
    'Submitted': 'info',
    'Processing': 'warning',
    'Resolved': 'success',
    'Closed': ''
  }
  return map[status] || 'info'
}

const getStatusText = (status) => {
  const map = {
    'Active': '活跃',
    'Planning': '规划中',
    'InProgress': '进行中',
    'Completed': '已完成',
    'Submitted': '已提交',
    'Processing': '处理中',
    'Resolved': '已解决',
    'Closed': '已关闭'
  }
  return map[status] || status
}

const loadStats = async () => {
  try {
    const [customers, feedbacks, projects, documents] = await Promise.all([
      getCustomers(),
      getFeedbacks(),
      getProjects(),
      getDocuments()
    ])

    stats.value = {
      customerCount: customers.length || 0,
      feedbackCount: feedbacks.length || 0,
      projectCount: projects.length || 0,
      documentCount: documents.length || 0
    }

    recentFeedbacks.value = (feedbacks || []).slice(0, 5)
    recentProjects.value = (projects || []).slice(0, 5)
  } catch (error) {
    console.error('Load stats failed:', error)
  }
}

onMounted(() => {
  loadStats()
})
</script>
