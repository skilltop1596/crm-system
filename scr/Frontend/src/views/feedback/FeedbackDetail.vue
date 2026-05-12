<template>
  <div class="feedback-detail">
    <div class="page-header">
      <h2>反馈详情</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-card v-if="feedback" class="detail-card">
      <div class="detail-header">
        <div class="feedback-info">
          <h3>{{ feedback.title }}</h3>
          <span class="feedback-no">编号: {{ feedback.feedbackNo }}</span>
        </div>
        <div class="feedback-tags">
          <el-tag :type="getPriorityType(feedback.priority)">{{ feedback.priority }}</el-tag>
          <el-tag :type="getStatusType(feedback.status)">{{ feedback.status }}</el-tag>
        </div>
      </div>
      
      <div class="detail-content">
        <div class="info-row">
          <span class="label">客户名称:</span>
          <span class="value">{{ feedback.customerName }}</span>
        </div>
        <div class="info-row">
          <span class="label">反馈类型:</span>
          <span class="value">{{ feedback.feedbackType }}</span>
        </div>
        <div class="info-row">
          <span class="label">描述:</span>
          <span class="value description">{{ feedback.content }}</span>
        </div>
        <div class="info-row">
          <span class="label">创建人:</span>
          <span class="value">{{ feedback.creater }}</span>
        </div>
        <div class="info-row">
          <span class="label">创建时间:</span>
          <span class="value">{{ feedback.createTime }}</span>
        </div>
      </div>
      
      <div class="status-section">
        <h4>状态变更</h4>
        <el-form :model="statusForm" class="status-form">
          <el-form-item label="处理状态">
            <el-select v-model="statusForm.status" placeholder="请选择状态">
              <el-option label="待受理" value="Submitted" />
              <el-option label="已受理" value="Accepted" />
              <el-option label="分析中" value="Analyzed" />
              <el-option label="已计划" value="Planned" />
              <el-option label="已实施" value="Implemented" />
              <el-option label="已完成" value="Completed" />
            </el-select>
          </el-form-item>
          <el-form-item label="处理备注">
            <el-textarea v-model="statusForm.remark" placeholder="请输入处理备注" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="handleUpdateStatus">更新状态</el-button>
          </el-form-item>
        </el-form>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getFeedbackById, updateFeedback } from '../../api/feedback'

const router = useRouter()

const feedback = ref(null)

const statusForm = reactive({
  status: '',
  remark: ''
})

const getPriorityType = (priority) => {
  const types = {
    'P0': 'danger',
    'P1': 'warning',
    'P2': 'info',
    'P3': 'default'
  }
  return types[priority] || 'default'
}

const getStatusType = (status) => {
  const types = {
    'Submitted': 'warning',
    'Accepted': 'info',
    'Analyzed': 'primary',
    'Planned': 'success',
    'Implemented': 'success',
    'Completed': 'success'
  }
  return types[status] || 'default'
}

const loadFeedback = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      feedback.value = await getFeedbackById(id)
      statusForm.status = feedback.value.status
    } catch (error) {
      console.error('加载反馈失败:', error)
    }
  }
}

const handleBack = () => {
  router.push('/feedback')
}

const handleUpdateStatus = async () => {
  try {
    const data = {
      id: feedback.value.id,
      status: statusForm.status,
      remark: statusForm.remark
    }
    await updateFeedback(data)
    feedback.value.status = statusForm.status
  } catch (error) {
    console.error('更新状态失败:', error)
  }
}

onMounted(() => {
  loadFeedback()
})
</script>

<style scoped>
.feedback-detail {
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

.feedback-info h3 {
  margin: 0 0 5px 0;
  font-size: 18px;
}

.feedback-no {
  color: #909399;
  font-size: 14px;
}

.feedback-tags {
  display: flex;
  gap: 10px;
}

.detail-content {
  padding: 10px 0;
  margin-bottom: 20px;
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

.status-section {
  padding-top: 20px;
  border-top: 1px solid #eee;
}

.status-section h4 {
  margin: 0 0 15px 0;
}

.status-form {
  max-width: 400px;
}
</style>