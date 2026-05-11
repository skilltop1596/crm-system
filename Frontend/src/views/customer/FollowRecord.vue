<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">跟进记录</h1>
        <p class="page-subtitle">管理客户跟进记录</p>
      </div>
      <div class="page-actions">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          新增跟进
        </el-button>
      </div>
    </div>

    <div class="search-bar">
      <el-input v-model="searchKeyword" placeholder="搜索跟进内容..." class="search-input" clearable @keyup.enter="handleSearch">
        <template #prefix><el-icon><Search /></el-icon></template>
      </el-input>
      <el-button type="primary" @click="handleSearch">搜索</el-button>
      <el-button @click="handleReset">重置</el-button>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <el-table :data="records" border v-loading="loading" stripe class="data-table">
        <el-table-column prop="customerName" label="客户名称" width="150" />
        <el-table-column prop="followType" label="跟进方式" width="100" />
        <el-table-column prop="content" label="跟进内容" min-width="250" show-overflow-tooltip />
        <el-table-column prop="followUser" label="跟进人" width="100" />
        <el-table-column prop="followTime" label="跟进时间" width="160" />
        <el-table-column prop="nextFollowTime" label="下次跟进时间" width="160" />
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
        <el-form-item label="客户名称" prop="customerId">
          <el-select v-model="form.customerId" placeholder="请选择客户" style="width: 100%" filterable>
            <el-option v-for="c in customers" :key="c.id" :label="c.customerName" :value="c.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="跟进方式" prop="followType">
          <el-select v-model="form.followType" placeholder="请选择跟进方式" style="width: 100%">
            <el-option label="电话" value="电话" />
            <el-option label="邮件" value="邮件" />
            <el-option label="拜访" value="拜访" />
            <el-option label="会议" value="会议" />
            <el-option label="其他" value="其他" />
          </el-select>
        </el-form-item>
        <el-form-item label="跟进时间" prop="followTime">
          <el-date-picker v-model="form.followTime" type="datetime" placeholder="选择跟进时间" style="width: 100%" value-format="YYYY-MM-DD HH:mm:ss" />
        </el-form-item>
        <el-form-item label="跟进内容" prop="content">
          <el-input v-model="form.content" type="textarea" placeholder="请输入跟进内容" :rows="4" />
        </el-form-item>
        <el-form-item label="下次跟进" prop="nextFollowTime">
          <el-date-picker v-model="form.nextFollowTime" type="datetime" placeholder="选择下次跟进时间" style="width: 100%" value-format="YYYY-MM-DD HH:mm:ss" />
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
import { getFollowRecords, createFollowRecord, updateFollowRecord, deleteFollowRecord } from '../../api/customer'
import { getCustomers } from '../../api/customer'

const records = ref([])
const customers = ref([])
const loading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('新增跟进')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)
const searchKeyword = ref('')

const form = reactive({
  id: null,
  customerId: null,
  followType: '',
  followTime: '',
  content: '',
  nextFollowTime: ''
})

const rules = {
  customerId: [{ required: true, message: '请选择客户', trigger: 'change' }],
  followType: [{ required: true, message: '请选择跟进方式', trigger: 'change' }],
  followTime: [{ required: true, message: '请选择跟进时间', trigger: 'change' }],
  content: [{ required: true, message: '请输入跟进内容', trigger: 'blur' }]
}

const loadRecords = async () => {
  loading.value = true
  try {
    records.value = await getFollowRecords()
    if (searchKeyword.value) {
      records.value = records.value.filter(r => r.content?.includes(searchKeyword.value))
    }
  } catch (error) {
    console.error('加载跟进记录失败:', error)
    ElMessage.error('加载跟进记录失败')
  } finally {
    loading.value = false
  }
}

const loadCustomers = async () => {
  try {
    customers.value = await getCustomers()
  } catch (error) {
    console.error('加载客户失败:', error)
  }
}

const handleSearch = () => { loadRecords() }
const handleReset = () => { searchKeyword.value = ''; loadRecords() }

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = '新增跟进'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (row) => {
  isEdit.value = true
  dialogTitle.value = '编辑跟进'
  Object.assign(form, row)
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, { id: null, customerId: null, followType: '', followTime: '', content: '', nextFollowTime: '' })
  formRef.value?.resetFields()
}

const handleSubmit = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      submitting.value = true
      try {
        if (isEdit.value) {
          await updateFollowRecord(form)
          ElMessage.success('更新成功')
        } else {
          await createFollowRecord(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadRecords()
      } catch (error) {
        console.error('保存跟进记录失败:', error)
        ElMessage.error('保存跟进记录失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (row) => {
  try {
    await ElMessageBox.confirm('确定要删除该跟进记录吗？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    await deleteFollowRecord(row.id)
    ElMessage.success('删除成功')
    loadRecords()
  } catch (error) {
    if (error !== 'cancel') { console.error('删除跟进记录失败:', error); ElMessage.error('删除跟进记录失败') }
  }
}

onMounted(() => { loadRecords(); loadCustomers() })
</script>

<style scoped>
.page-subtitle { color: var(--color-text-secondary); font-size: 14px; margin-top: 4px; }
</style>