<template>
  <div class="project-detail">
    <div class="page-header">
      <h2>项目详情</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-card v-if="project" class="detail-card">
      <div class="detail-header">
        <div class="project-info">
          <h3>{{ project.projectName }}</h3>
          <span class="project-no">编号: {{ project.projectNo }}</span>
        </div>
        <el-tag :type="getStatusType(project.status)">{{ project.status }}</el-tag>
      </div>
      
      <div class="detail-content">
        <div class="info-row">
          <span class="label">客户名称:</span>
          <span class="value">{{ project.customerName }}</span>
        </div>
        <div class="info-row">
          <span class="label">项目经理:</span>
          <span class="value">{{ project.projectManager }}</span>
        </div>
        <div class="info-row">
          <span class="label">开始日期:</span>
          <span class="value">{{ project.startDate }}</span>
        </div>
        <div class="info-row">
          <span class="label">结束日期:</span>
          <span class="value">{{ project.endDate }}</span>
        </div>
        <div class="info-row">
          <span class="label">描述:</span>
          <span class="value description">{{ project.description }}</span>
        </div>
        <div class="info-row">
          <span class="label">创建时间:</span>
          <span class="value">{{ project.createTime }}</span>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getProjectById } from '../../api/project'

const router = useRouter()

const project = ref(null)

const getStatusType = (status) => {
  const types = {
    'Planning': 'info',
    'Analyzing': 'primary',
    'Developing': 'warning',
    'Testing': 'success',
    'Completed': 'success',
    'Archived': 'default'
  }
  return types[status] || 'default'
}

const loadProject = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      project.value = await getProjectById(id)
    } catch (error) {
      console.error('加载项目失败:', error)
    }
  }
}

const handleBack = () => {
  router.push('/project')
}

onMounted(() => {
  loadProject()
})
</script>

<style scoped>
.project-detail {
  padding: 20px;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0;
  font-size: 20px;
}

.detail-card {
  max-width: 800px;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 15px;
  border-bottom: 1px solid #eee;
}

.project-info h3 {
  margin: 0 0 5px 0;
  font-size: 18px;
}

.project-no {
  color: #909399;
  font-size: 14px;
}

.detail-content {
  padding: 10px 0;
}

.info-row {
  display: flex;
  padding: 10px 0;
  border-bottom: 1px solid #f5f5f5;
}

.info-row:last-child {
  border-bottom: none;
}

.label {
  width: 100px;
  color: #909399;
}

.value {
  flex: 1;
}

.value.description {
  white-space: pre-wrap;
}
</style>