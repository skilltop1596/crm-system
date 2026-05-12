<template>
  <div class="feedback-form">
    <div class="page-header">
      <h2>新增反馈</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-form ref="formRef" :model="form" :rules="rules" class="form-container" label-width="120px">
      <el-form-item label="反馈标题" prop="title">
        <el-input v-model="form.title" placeholder="请输入反馈标题" />
      </el-form-item>
      
      <el-form-item label="客户名称" prop="customerId">
        <el-select v-model="form.customerId" placeholder="请选择客户">
          <el-option v-for="c in customers" :key="c.id" :label="c.customerName" :value="c.id" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="反馈类型" prop="feedbackType">
        <el-select v-model="form.feedbackType" placeholder="请选择反馈类型">
          <el-option label="缺陷反馈" value="缺陷反馈" />
          <el-option label="功能建议" value="功能建议" />
          <el-option label="咨询问题" value="咨询问题" />
          <el-option label="其他" value="其他" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="优先级" prop="priority">
        <el-select v-model="form.priority" placeholder="请选择优先级">
          <el-option label="P0-紧急" value="P0" />
          <el-option label="P1-高" value="P1" />
          <el-option label="P2-中" value="P2" />
          <el-option label="P3-低" value="P3" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="反馈内容" prop="content">
        <el-textarea v-model="form.content" placeholder="请输入反馈内容" rows="5" />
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
import { createFeedback } from '../../api/feedback'
import { getCustomers } from '../../api/customer'

const router = useRouter()

const formRef = ref(null)
const customers = ref([])

const form = reactive({
  title: '',
  customerId: '',
  feedbackType: '',
  priority: '',
  content: ''
})

const rules = {
  title: [{ required: true, message: '请输入反馈标题', trigger: 'blur' }],
  customerId: [{ required: true, message: '请选择客户', trigger: 'blur' }],
  feedbackType: [{ required: true, message: '请选择反馈类型', trigger: 'blur' }],
  priority: [{ required: true, message: '请选择优先级', trigger: 'blur' }],
  content: [{ required: true, message: '请输入反馈内容', trigger: 'blur' }]
}

const loadCustomers = async () => {
  try {
    customers.value = await getCustomers()
  } catch (error) {
    console.error('加载客户失败:', error)
  }
}

const handleSubmit = async () => {
  try {
    await formRef.value.validate()
    await createFeedback(form)
    router.push('/feedback')
  } catch (error) {
    console.error('保存反馈失败:', error)
  }
}

const handleBack = () => {
  router.push('/feedback')
}

onMounted(() => {
  loadCustomers()
})
</script>

<style scoped>
.feedback-form {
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