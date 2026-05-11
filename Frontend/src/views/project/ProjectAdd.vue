<template>
  <div class="project-form">
    <div class="page-header">
      <h2>{{ isEdit ? '编辑项目' : '新增项目' }}</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-form ref="formRef" :model="form" :rules="rules" class="form-container" label-width="120px">
      <el-form-item label="项目编号" v-if="isEdit">
        <el-input v-model="form.projectNo" disabled />
      </el-form-item>
      
      <el-form-item label="项目名称" prop="projectName">
        <el-input v-model="form.projectName" placeholder="请输入项目名称" />
      </el-form-item>
      
      <el-form-item label="客户名称" prop="customerId">
        <el-select v-model="form.customerId" placeholder="请选择客户">
          <el-option v-for="c in customers" :key="c.id" :label="c.customerName" :value="c.id" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="项目经理" prop="projectManager">
        <el-input v-model="form.projectManager" placeholder="请输入项目经理" />
      </el-form-item>
      
      <el-form-item label="开始日期" prop="startDate">
        <el-date-picker v-model="form.startDate" type="date" placeholder="请选择开始日期" />
      </el-form-item>
      
      <el-form-item label="结束日期" prop="endDate">
        <el-date-picker v-model="form.endDate" type="date" placeholder="请选择结束日期" />
      </el-form-item>
      
      <el-form-item label="项目状态" v-if="isEdit">
        <el-select v-model="form.status">
          <el-option label="规划中" value="Planning" />
          <el-option label="分析中" value="Analyzing" />
          <el-option label="开发中" value="Developing" />
          <el-option label="测试中" value="Testing" />
          <el-option label="已完成" value="Completed" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="项目描述">
        <el-textarea v-model="form.description" placeholder="请输入项目描述" rows="4" />
      </el-form-item>
      
      <el-form-item>
        <el-button type="primary" @click="handleSubmit">{{ isEdit ? '更新' : '保存' }}</el-button>
        <el-button @click="handleBack">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { createProject, updateProject, getProjectById } from '../../api/project'
import { getCustomers } from '../../api/customer'

const router = useRouter()

const formRef = ref(null)
const customers = ref([])

const isEdit = computed(() => {
  const urlParams = new URLSearchParams(window.location.search)
  return urlParams.has('id')
})

const form = reactive({
  id: 0,
  projectNo: '',
  projectName: '',
  customerId: '',
  projectManager: '',
  startDate: '',
  endDate: '',
  status: '',
  description: ''
})

const rules = {
  projectName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
  customerId: [{ required: true, message: '请选择客户', trigger: 'blur' }],
  projectManager: [{ required: true, message: '请输入项目经理', trigger: 'blur' }],
  startDate: [{ required: true, message: '请选择开始日期', trigger: 'blur' }],
  endDate: [{ required: true, message: '请选择结束日期', trigger: 'blur' }]
}

const loadCustomers = async () => {
  try {
    customers.value = await getCustomers()
  } catch (error) {
    console.error('加载客户失败:', error)
  }
}

const loadProject = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      const data = await getProjectById(id)
      Object.assign(form, data)
    } catch (error) {
      console.error('加载项目失败:', error)
    }
  }
}

const handleSubmit = async () => {
  try {
    await formRef.value.validate()
    if (isEdit.value) {
      await updateProject(form)
    } else {
      await createProject(form)
    }
    router.push('/project')
  } catch (error) {
    console.error('保存项目失败:', error)
  }
}

const handleBack = () => {
  router.push('/project')
}

onMounted(() => {
  loadCustomers()
  if (isEdit.value) {
    loadProject()
  }
})
</script>

<style scoped>
.project-form {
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