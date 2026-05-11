<template>
  <div class="customer-form">
    <div class="page-header">
      <h2>编辑客户</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-form ref="formRef" :model="form" :rules="rules" class="form-container" label-width="120px">
      <el-form-item label="客户编号">
        <el-input v-model="form.customerNo" disabled />
      </el-form-item>
      
      <el-form-item label="客户名称" prop="customerName">
        <el-input v-model="form.customerName" placeholder="请输入客户名称" />
      </el-form-item>
      
      <el-form-item label="客户简称" prop="shortName">
        <el-input v-model="form.shortName" placeholder="请输入客户简称" />
      </el-form-item>
      
      <el-form-item label="联系人" prop="contactName">
        <el-input v-model="form.contactName" placeholder="请输入联系人" />
      </el-form-item>
      
      <el-form-item label="联系电话" prop="phone">
        <el-input v-model="form.phone" placeholder="请输入联系电话" />
      </el-form-item>
      
      <el-form-item label="邮箱">
        <el-input v-model="form.email" placeholder="请输入邮箱" />
      </el-form-item>
      
      <el-form-item label="地址">
        <el-input v-model="form.address" placeholder="请输入地址" />
      </el-form-item>
      
      <el-form-item label="行业">
        <el-select v-model="form.industry" placeholder="请选择行业">
          <el-option label="制造业" value="制造业" />
          <el-option label="服务业" value="服务业" />
          <el-option label="金融" value="金融" />
          <el-option label="科技" value="科技" />
          <el-option label="其他" value="其他" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="客户等级" prop="customerLevel">
        <el-select v-model="form.customerLevel" placeholder="请选择客户等级">
          <el-option label="A" value="A" />
          <el-option label="B" value="B" />
          <el-option label="C" value="C" />
          <el-option label="D" value="D" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="客户来源">
        <el-select v-model="form.source" placeholder="请选择客户来源">
          <el-option label="网站" value="网站" />
          <el-option label="电话营销" value="电话营销" />
          <el-option label="展会" value="展会" />
          <el-option label="转介绍" value="转介绍" />
          <el-option label="其他" value="其他" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="备注">
        <el-textarea v-model="form.remark" placeholder="请输入备注" />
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
import { getCustomerById, updateCustomer } from '../../api/customer'

const router = useRouter()

const formRef = ref(null)

const form = reactive({
  id: 0,
  customerNo: '',
  customerName: '',
  shortName: '',
  contactName: '',
  phone: '',
  email: '',
  address: '',
  industry: '',
  customerLevel: '',
  source: '',
  remark: ''
})

const rules = {
  customerName: [{ required: true, message: '请输入客户名称', trigger: 'blur' }],
  contactName: [{ required: true, message: '请输入联系人', trigger: 'blur' }],
  phone: [{ required: true, message: '请输入联系电话', trigger: 'blur' }],
  customerLevel: [{ required: true, message: '请选择客户等级', trigger: 'blur' }]
}

const loadCustomer = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      const data = await getCustomerById(id)
      Object.assign(form, data)
    } catch (error) {
      console.error('加载客户失败:', error)
    }
  }
}

const handleSubmit = async () => {
  try {
    await formRef.value.validate()
    await updateCustomer(form)
    router.push('/customer')
  } catch (error) {
    console.error('更新客户失败:', error)
  }
}

const handleBack = () => {
  router.push('/customer')
}

onMounted(() => {
  loadCustomer()
})
</script>

<style scoped>
.customer-form {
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