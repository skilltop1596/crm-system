<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">工单反馈</h1>
        <p class="page-subtitle">管理所有工单和反馈</p>
      </div>
      <div class="page-actions">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          新增工单
        </el-button>
      </div>
    </div>

    <div class="search-bar">
      <el-input v-model="searchKeyword" placeholder="搜索工单号或内容..." class="search-input" clearable @keyup.enter="handleSearch">
        <template #prefix><el-icon><Search /></el-icon></template>
      </el-input>
      <el-button type="primary" @click="handleSearch">搜索</el-button>
      <el-button @click="handleReset">重置</el-button>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <el-table :data="feedbacks" border v-loading="loading" stripe class="data-table">
        <el-table-column prop="feedbackNo" label="工单号" width="140" />
        <el-table-column prop="feedbackType" label="类型" width="100" />
        <el-table-column prop="priority" label="优先级" width="80">
          <template #default="scope">
            <el-tag :type="getPriorityType(scope.row.priority)" size="small">{{ scope.row.priority }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="feedbackContent" label="反馈内容" min-width="200" show-overflow-tooltip />
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="getStatusType(scope.row.status)" size="small">{{ getStatusText(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="创建时间" width="160" />
        <el-table-column label="操作" width="180">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="600px" :close-on-click-modal="false" destroy-on-close>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="工单号" prop="feedbackNo">
          <el-input v-model="form.feedbackNo" placeholder="请输入工单号" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="类型" prop="feedbackType">
          <el-select v-model="form.feedbackType" placeholder="请选择类型" style="width: 100%">
            <el-option label="功能建议" value="功能建议" />
            <el-option label="Bug反馈" value="Bug反馈" />
            <el-option label="性能问题" value="性能问题" />
            <el-option label="其他" value="其他" />
          </el-select>
        </el-form-item>
        <el-form-item label="优先级" prop="priority">
          <el-select v-model="form.priority" placeholder="请选择优先级" style="width: 100%">
            <el-option label="高" value="高" />
            <el-option label="中" value="中" />
            <el-option label="低" value="低" />
          </el-select>
        </el-form-item>
        <el-form-item label="反馈内容" prop="feedbackContent">
          <el-input v-model="form.feedbackContent" type="textarea" placeholder="请输入反馈内容" :rows="4" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="form.status" placeholder="请选择状态" style="width: 100%">
            <el-option label="已提交" value="Submitted" />
            <el-option label="处理中" value="Processing" />
            <el-option label="已解决" value="Resolved" />
            <el-option label="已关闭" value="Closed" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="submitting">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search } from '@element-plus/icons-vue'
import { getFeedbacks, createFeedback, updateFeedback, deleteFeedback } from '../../api/feedback'

const feedbacks = ref([])
const loading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('新增工单')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)
const searchKeyword = ref('')

const form = reactive({
  id: null,
  feedbackNo: '',
  feedbackType: '',
  priority: '',
  feedbackContent: '',
  status: 'Submitted'
})

const rules = {
  feedbackNo: [{ required: true, message: '请输入工单号', trigger: 'blur' }],
  feedbackType: [{ required: true, message: '请选择类型', trigger: 'change' }],
  priority: [{ required: true, message: '请选择优先级', trigger: 'change' }],
  feedbackContent: [{ required: true, message: '请输入反馈内容', trigger: 'blur' }]
}

const getPriorityType = (priority) => ({ '高': 'danger', '中': 'warning', '低': 'info' }[priority] || 'info')
const getStatusType = (status) => ({ 'Submitted': 'info', 'Processing': 'warning', 'Resolved': 'success', 'Closed': '' }[status] || 'info')
const getStatusText = (status) => ({ 'Submitted': '已提交', 'Processing': '处理中', 'Resolved': '已解决', 'Closed': '已关闭' }[status] || status)

const loadFeedbacks = async () => {
  loading.value = true
  try {
    feedbacks.value = await getFeedbacks()
    if (searchKeyword.value) {
      feedbacks.value = feedbacks.value.filter(f => f.feedbackNo?.includes(searchKeyword.value) || f.feedbackContent?.includes(searchKeyword.value))
    }
  } catch (error) {
    console.error('加载工单失败:', error)
    ElMessage.error('加载工单失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => { loadFeedbacks() }
const handleReset = () => { searchKeyword.value = ''; loadFeedbacks() }

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = '新增工单'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (row) => {
  isEdit.value = true
  dialogTitle.value = '编辑工单'
  Object.assign(form, { id: row.id, feedbackNo: row.feedbackNo, feedbackType: row.feedbackType, priority: row.priority, feedbackContent: row.feedbackContent, status: row.status })
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, { id: null, feedbackNo: '', feedbackType: '', priority: '', feedbackContent: '', status: 'Submitted' })
  formRef.value?.resetFields()
}

const handleSubmit = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      submitting.value = true
      try {
        if (isEdit.value) {
          await updateFeedback(form)
          ElMessage.success('更新成功')
        } else {
          await createFeedback(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadFeedbacks()
      } catch (error) {
        console.error('保存工单失败:', error)
        ElMessage.error('保存工单失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (row) => {
  try {
    await ElMessageBox.confirm('确定要删除该工单吗？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    await deleteFeedback(row.id)
    ElMessage.success('删除成功')
    loadFeedbacks()
  } catch (error) {
    if (error !== 'cancel') { console.error('删除工单失败:', error); ElMessage.error('删除工单失败') }
  }
}

onMounted(() => { loadFeedbacks() })
</script>

<style scoped>
.page-subtitle { color: var(--color-text-secondary); font-size: 14px; margin-top: 4px; }
</style>