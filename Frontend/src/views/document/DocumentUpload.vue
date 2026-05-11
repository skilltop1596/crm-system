<template>
  <div class="document-upload">
    <div class="page-header">
      <h2>上传文档</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-form ref="formRef" :model="form" :rules="rules" class="form-container" label-width="120px">
      <el-form-item label="文档名称" prop="documentName">
        <el-input v-model="form.documentName" placeholder="请输入文档名称" />
      </el-form-item>
      
      <el-form-item label="所属项目" prop="projectId">
        <el-select v-model="form.projectId" placeholder="请选择项目">
          <el-option v-for="p in projects" :key="p.id" :label="p.projectName" :value="p.id" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="功能模块" prop="moduleId">
        <el-select v-model="form.moduleId" placeholder="请选择模块">
          <el-option v-for="m in modules" :key="m.id" :label="m.moduleName" :value="m.id" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="文档类型" prop="documentType">
        <el-select v-model="form.documentType" placeholder="请选择文档类型">
          <el-option label="需求文档" value="需求文档" />
          <el-option label="设计文档" value="设计文档" />
          <el-option label="开发文档" value="开发文档" />
          <el-option label="测试文档" value="测试文档" />
          <el-option label="其他" value="其他" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="文件上传">
        <el-upload
          class="upload-demo"
          action="/api/document/upload"
          :file-list="fileList"
          :before-upload="beforeUpload"
          :on-success="onUploadSuccess"
          :on-error="onUploadError"
        >
          <el-button size="small" type="primary">点击上传</el-button>
          <template #tip>
            <div class="el-upload__tip">只能上传文件</div>
          </template>
        </el-upload>
      </el-form-item>
      
      <el-form-item label="版本说明">
        <el-textarea v-model="form.versionDesc" placeholder="请输入版本说明" />
      </el-form-item>
      
      <el-form-item>
        <el-button type="primary" @click="handleSubmit">保存</el-button>
        <el-button @click="handleBack">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createDocument } from '../../api/document'
import { getProjects } from '../../api/project'
import { getModules } from '../../api/system'

const router = useRouter()

const formRef = ref(null)
const projects = ref([])
const modules = ref([])
const fileList = ref([])

const form = reactive({
  documentName: '',
  projectId: '',
  moduleId: '',
  documentType: '',
  filePath: '',
  fileSize: 0,
  fileType: '',
  versionDesc: ''
})

const rules = {
  documentName: [{ required: true, message: '请输入文档名称', trigger: 'blur' }],
  projectId: [{ required: true, message: '请选择项目', trigger: 'blur' }],
  moduleId: [{ required: true, message: '请选择模块', trigger: 'blur' }],
  documentType: [{ required: true, message: '请选择文档类型', trigger: 'blur' }]
}

const loadProjects = async () => {
  try {
    projects.value = await getProjects()
  } catch (error) {
    console.error('加载项目失败:', error)
  }
}

const loadModules = async () => {
  try {
    modules.value = await getModules()
  } catch (error) {
    console.error('加载模块失败:', error)
  }
}

const beforeUpload = async (file) => {
  form.documentName = file.name
  
  const formData = new FormData()
  formData.append('file', file)
  
  try {
    const response = await fetch('/api/document/upload', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('token')}`
      },
      body: formData
    })
    
    if (response.ok) {
      const data = await response.json()
      form.filePath = data.filePath
      form.fileSize = data.fileSize
      form.fileType = data.fileType
    } else {
      console.error('文件上传失败')
    }
  } catch (error) {
    console.error('文件上传失败:', error)
  }
  
  return false
}

const onUploadSuccess = () => {
  console.log('上传成功')
}

const onUploadError = () => {
  console.error('上传失败')
}

const handleSubmit = async () => {
  try {
    await formRef.value.validate()
    await createDocument(form)
    router.push('/document')
  } catch (error) {
    console.error('保存文档失败:', error)
  }
}

const handleBack = () => {
  router.push('/document')
}

onMounted(() => {
  loadProjects()
  loadModules()
})
</script>

<style scoped>
.document-upload {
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

.form-container {
  max-width: 600px;
}
</style>