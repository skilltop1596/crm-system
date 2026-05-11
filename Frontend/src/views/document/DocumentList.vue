<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">文档中心</h1>
        <p class="page-subtitle">管理所有文档</p>
      </div>
      <div class="page-actions">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          上传文档
        </el-button>
      </div>
    </div>

    <div class="search-bar">
      <el-input v-model="searchKeyword" placeholder="搜索文档名称或编号..." class="search-input" clearable @keyup.enter="handleSearch">
        <template #prefix><el-icon><Search /></el-icon></template>
      </el-input>
      <el-button type="primary" @click="handleSearch">搜索</el-button>
      <el-button @click="handleReset">重置</el-button>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <el-table :data="documents" border v-loading="loading" stripe class="data-table">
        <el-table-column prop="documentNo" label="文档编号" width="140" />
        <el-table-column prop="documentName" label="文档名称" min-width="200" show-overflow-tooltip />
        <el-table-column prop="documentType" label="文档类型" width="120" />
        <el-table-column prop="version" label="版本" width="80" />
        <el-table-column prop="fileType" label="文件类型" width="100" />
        <el-table-column prop="uploader" label="上传人" width="100" />
        <el-table-column prop="uploadTime" label="上传时间" width="160" />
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
        <el-form-item label="文档编号" prop="documentNo">
          <el-input v-model="form.documentNo" placeholder="请输入文档编号" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="文档名称" prop="documentName">
          <el-input v-model="form.documentName" placeholder="请输入文档名称" />
        </el-form-item>
        <el-form-item label="文档类型" prop="documentType">
          <el-select v-model="form.documentType" placeholder="请选择文档类型" style="width: 100%">
            <el-option label="需求文档" value="需求文档" />
            <el-option label="设计文档" value="设计文档" />
            <el-option label="开发文档" value="开发文档" />
            <el-option label="测试文档" value="测试文档" />
            <el-option label="用户手册" value="用户手册" />
            <el-option label="其他" value="其他" />
          </el-select>
        </el-form-item>
        <el-form-item label="版本" prop="version">
          <el-input v-model="form.version" placeholder="请输入版本号" />
        </el-form-item>
        <el-form-item label="版本说明" prop="versionDesc">
          <el-input v-model="form.versionDesc" type="textarea" placeholder="请输入版本说明" :rows="3" />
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
import { getDocuments, createDocument, updateDocument, deleteDocument } from '../../api/document'

const documents = ref([])
const loading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('上传文档')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)
const searchKeyword = ref('')

const form = reactive({
  id: null,
  documentNo: '',
  documentName: '',
  documentType: '',
  version: '1.0',
  versionDesc: ''
})

const rules = {
  documentNo: [{ required: true, message: '请输入文档编号', trigger: 'blur' }],
  documentName: [{ required: true, message: '请输入文档名称', trigger: 'blur' }],
  documentType: [{ required: true, message: '请选择文档类型', trigger: 'change' }]
}

const loadDocuments = async () => {
  loading.value = true
  try {
    documents.value = await getDocuments()
    if (searchKeyword.value) {
      documents.value = documents.value.filter(d => d.documentName?.includes(searchKeyword.value) || d.documentNo?.includes(searchKeyword.value))
    }
  } catch (error) {
    console.error('加载文档失败:', error)
    ElMessage.error('加载文档失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => { loadDocuments() }
const handleReset = () => { searchKeyword.value = ''; loadDocuments() }

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = '上传文档'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (row) => {
  isEdit.value = true
  dialogTitle.value = '编辑文档'
  Object.assign(form, row)
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, { id: null, documentNo: '', documentName: '', documentType: '', version: '1.0', versionDesc: '' })
  formRef.value?.resetFields()
}

const handleSubmit = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      submitting.value = true
      try {
        if (isEdit.value) {
          await updateDocument(form)
          ElMessage.success('更新成功')
        } else {
          await createDocument(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadDocuments()
      } catch (error) {
        console.error('保存文档失败:', error)
        ElMessage.error('保存文档失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (row) => {
  try {
    await ElMessageBox.confirm('确定要删除该文档吗？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    await deleteDocument(row.id)
    ElMessage.success('删除成功')
    loadDocuments()
  } catch (error) {
    if (error !== 'cancel') { console.error('删除文档失败:', error); ElMessage.error('删除文档失败') }
  }
}

onMounted(() => { loadDocuments() })
</script>

<style scoped>
.page-subtitle { color: var(--color-text-secondary); font-size: 14px; margin-top: 4px; }
</style>