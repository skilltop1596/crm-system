<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">项目管理</h1>
        <p class="page-subtitle">管理所有项目</p>
      </div>
      <div class="page-actions">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          新增项目
        </el-button>
      </div>
    </div>

    <div class="search-bar">
      <el-input v-model="searchKeyword" placeholder="搜索项目名称或编号..." class="search-input" clearable @keyup.enter="handleSearch">
        <template #prefix><el-icon><Search /></el-icon></template>
      </el-input>
      <el-button type="primary" @click="handleSearch">搜索</el-button>
      <el-button @click="handleReset">重置</el-button>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <el-table :data="projects" border v-loading="loading" stripe class="data-table">
        <el-table-column prop="projectNo" label="项目编号" width="140" />
        <el-table-column prop="projectName" label="项目名称" min-width="180" />
        <el-table-column prop="projectType" label="项目类型" width="120" />
        <el-table-column prop="responsiblePerson" label="负责人" width="100" />
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="getStatusType(scope.row.status)" size="small">{{ getStatusText(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="startTime" label="开始时间" width="120" />
        <el-table-column prop="endTime" label="结束时间" width="120" />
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
        <el-form-item label="项目编号" prop="projectNo">
          <el-input v-model="form.projectNo" placeholder="请输入项目编号" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="项目名称" prop="projectName">
          <el-input v-model="form.projectName" placeholder="请输入项目名称" />
        </el-form-item>
        <el-form-item label="项目类型" prop="projectType">
          <el-select v-model="form.projectType" placeholder="请选择项目类型" style="width: 100%">
            <el-option label="内部项目" value="内部项目" />
            <el-option label="外包项目" value="外包项目" />
            <el-option label="合作项目" value="合作项目" />
          </el-select>
        </el-form-item>
        <el-form-item label="负责人" prop="responsiblePerson">
          <el-input v-model="form.responsiblePerson" placeholder="请输入负责人" />
        </el-form-item>
        <el-form-item label="开始时间" prop="startTime">
          <el-date-picker v-model="form.startTime" type="date" placeholder="选择开始时间" style="width: 100%" value-format="YYYY-MM-DD" />
        </el-form-item>
        <el-form-item label="结束时间" prop="endTime">
          <el-date-picker v-model="form.endTime" type="date" placeholder="选择结束时间" style="width: 100%" value-format="YYYY-MM-DD" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="form.status" placeholder="请选择状态" style="width: 100%">
            <el-option label="规划中" value="Planning" />
            <el-option label="进行中" value="InProgress" />
            <el-option label="已完成" value="Completed" />
            <el-option label="已暂停" value="Suspended" />
          </el-select>
        </el-form-item>
        <el-form-item label="项目描述" prop="projectDesc">
          <el-input v-model="form.projectDesc" type="textarea" placeholder="请输入项目描述" :rows="3" />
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
import { getProjects, createProject, updateProject, deleteProject } from '../../api/project'

const projects = ref([])
const loading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('新增项目')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)
const searchKeyword = ref('')

const form = reactive({
  id: null,
  projectNo: '',
  projectName: '',
  projectType: '',
  responsiblePerson: '',
  startTime: '',
  endTime: '',
  status: 'Planning',
  projectDesc: ''
})

const rules = {
  projectNo: [{ required: true, message: '请输入项目编号', trigger: 'blur' }],
  projectName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
  projectType: [{ required: true, message: '请选择项目类型', trigger: 'change' }],
  responsiblePerson: [{ required: true, message: '请输入负责人', trigger: 'blur' }]
}

const getStatusType = (status) => ({ 'Planning': 'info', 'InProgress': 'warning', 'Completed': 'success', 'Suspended': 'danger' }[status] || 'info')
const getStatusText = (status) => ({ 'Planning': '规划中', 'InProgress': '进行中', 'Completed': '已完成', 'Suspended': '已暂停' }[status] || status)

const loadProjects = async () => {
  loading.value = true
  try {
    projects.value = await getProjects()
    if (searchKeyword.value) {
      projects.value = projects.value.filter(p => p.projectName?.includes(searchKeyword.value) || p.projectNo?.includes(searchKeyword.value))
    }
  } catch (error) {
    console.error('加载项目失败:', error)
    ElMessage.error('加载项目失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => { loadProjects() }
const handleReset = () => { searchKeyword.value = ''; loadProjects() }

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = '新增项目'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (row) => {
  isEdit.value = true
  dialogTitle.value = '编辑项目'
  Object.assign(form, row)
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, { id: null, projectNo: '', projectName: '', projectType: '', responsiblePerson: '', startTime: '', endTime: '', status: 'Planning', projectDesc: '' })
  formRef.value?.resetFields()
}

const handleSubmit = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      submitting.value = true
      try {
        if (isEdit.value) {
          await updateProject(form)
          ElMessage.success('更新成功')
        } else {
          await createProject(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadProjects()
      } catch (error) {
        console.error('保存项目失败:', error)
        ElMessage.error('保存项目失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (row) => {
  try {
    await ElMessageBox.confirm('确定要删除该项目吗？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    await deleteProject(row.id)
    ElMessage.success('删除成功')
    loadProjects()
  } catch (error) {
    if (error !== 'cancel') { console.error('删除项目失败:', error); ElMessage.error('删除项目失败') }
  }
}

onMounted(() => { loadProjects() })
</script>

<style scoped>
.page-subtitle { color: var(--color-text-secondary); font-size: 14px; margin-top: 4px; }
</style>