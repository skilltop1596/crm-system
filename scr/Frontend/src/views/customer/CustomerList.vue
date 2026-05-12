<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">客户管理</h1>
        <p class="page-subtitle">管理所有客户信息</p>
      </div>
      <div class="page-actions">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          添加客户
        </el-button>
      </div>
    </div>

    <div class="search-bar">
      <el-input
        v-model="searchKeyword"
        placeholder="搜索客户名称、编号或电话"
        class="search-input"
        clearable
        @clear="handleSearch"
        @keyup.enter="handleSearch"
      >
        <template #prefix>
          <el-icon><Search /></el-icon>
        </template>
      </el-input>
      <el-button type="primary" @click="handleSearch">搜索</el-button>
      <el-button @click="handleReset">重置</el-button>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <el-table
        :data="customers"
        border
        v-loading="loading"
        stripe
        class="data-table"
      >
        <el-table-column prop="customerNo" label="客户编号" width="140" />
        <el-table-column prop="customerName" label="客户名称" min-width="180" />
        <el-table-column prop="industry" label="所属行业" width="120" />
        <el-table-column prop="customerLevel" label="客户等级" width="100">
          <template #default="scope">
            <el-tag :type="getLevelType(scope.row.customerLevel)" size="small">
              {{ getLevelText(scope.row.customerLevel) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="contactPhone" label="联系电话" width="140" />
        <el-table-column prop="responsiblePerson" label="负责人" width="100" />
        <el-table-column prop="status" label="状态" width="80">
          <template #default="scope">
            <el-tag :type="scope.row.status === 'Active' ? 'success' : 'danger'" size="small">
              {{ scope.row.status === 'Active' ? '活跃' : '停用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="创建时间" width="160" />
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="600px"
      :close-on-click-modal="false"
      destroy-on-close
      class="glass-modal"
    >
      <el-form ref="formRef" :model="form" :rules="rules" label-width="110px">
        <el-form-item label="客户编号" prop="customerNo">
          <el-input v-model="form.customerNo" placeholder="请输入客户编号" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="客户名称" prop="customerName">
          <el-input v-model="form.customerName" placeholder="请输入客户名称" />
        </el-form-item>
        <el-form-item label="所属行业" prop="industry">
          <el-input v-model="form.industry" placeholder="请输入所属行业" />
        </el-form-item>
        <el-form-item label="客户等级" prop="customerLevel">
          <el-select v-model="form.customerLevel" placeholder="请选择客户等级" style="width: 100%">
            <el-option label="A级" value="A-Class" />
            <el-option label="B级" value="B-Class" />
            <el-option label="C级" value="C-Class" />
          </el-select>
        </el-form-item>
        <el-form-item label="客户来源" prop="source">
          <el-input v-model="form.source" placeholder="请输入客户来源" />
        </el-form-item>
        <el-form-item label="联系电话" prop="contactPhone">
          <el-input v-model="form.contactPhone" placeholder="请输入联系电话" />
        </el-form-item>
        <el-form-item label="联系地址" prop="address">
          <el-input v-model="form.address" placeholder="请输入联系地址" />
        </el-form-item>
        <el-form-item label="负责人" prop="responsiblePerson">
          <el-input v-model="form.responsiblePerson" placeholder="请输入负责人" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-radio-group v-model="form.status">
            <el-radio label="Active">活跃</el-radio>
            <el-radio label="Inactive">停用</el-radio>
          </el-radio-group>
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
import { getCustomers, createCustomer, updateCustomer, deleteCustomer } from '../../api/customer'

const customers = ref([])
const loading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('Add Customer')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)
const searchKeyword = ref('')

const pagination = reactive({
  page: 1,
  pageSize: 10,
  total: 0
})

const form = reactive({
  id: null,
  customerNo: '',
  customerName: '',
  industry: '',
  customerLevel: '',
  source: '',
  contactPhone: '',
  address: '',
  responsiblePerson: '',
  status: 'Active'
})

const rules = {
  customerNo: [{ required: true, message: '请输入客户编号', trigger: 'blur' }],
  customerName: [{ required: true, message: '请输入客户名称', trigger: 'blur' }],
  contactPhone: [{ required: true, message: '请输入联系电话', trigger: 'blur' }]
}

const getLevelType = (level) => {
  const map = { 'A-Class': 'success', 'B-Class': 'warning', 'C-Class': 'info' }
  return map[level] || 'info'
}

const getLevelText = (level) => {
  const map = { 'A-Class': 'A级', 'B-Class': 'B级', 'C-Class': 'C级' }
  return map[level] || '-'
}

const loadCustomers = async () => {
  loading.value = true
  try {
    const data = await getCustomers()
    customers.value = data || []
    pagination.total = customers.value.length
    if (searchKeyword.value) {
      customers.value = customers.value.filter(c =>
        c.customerName?.includes(searchKeyword.value) ||
        c.customerNo?.includes(searchKeyword.value) ||
        c.contactPhone?.includes(searchKeyword.value)
      )
    }
  } catch (error) {
    console.error('Load customers failed:', error)
    ElMessage.error('加载客户列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  loadCustomers()
}

const handleReset = () => {
  searchKeyword.value = ''
  loadCustomers()
}

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = 'Add Customer'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (row) => {
  isEdit.value = true
  dialogTitle.value = 'Edit Customer'
  Object.assign(form, row)
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, {
    id: null, customerNo: '', customerName: '', industry: '', customerLevel: '',
    source: '', contactPhone: '', address: '', responsiblePerson: '', status: 'Active'
  })
  formRef.value?.resetFields()
}

const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid) => {
    if (valid) {
      submitting.value = true
      try {
        if (isEdit.value) {
          await updateCustomer(form)
          ElMessage.success('更新成功')
        } else {
          await createCustomer(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadCustomers()
      } catch (error) {
        console.error('Save customer failed:', error)
        ElMessage.error('保存客户失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (row) => {
  try {
    await ElMessageBox.confirm('确定要删除此客户吗?', '警告', {
      confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning'
    })
    await deleteCustomer(row.id)
    ElMessage.success('删除成功')
    loadCustomers()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Delete customer failed:', error)
      ElMessage.error('Delete customer failed')
    }
  }
}

const handleSizeChange = () => {
  loadCustomers()
}

const handlePageChange = () => {
  loadCustomers()
}

onMounted(() => {
  loadCustomers()
})
</script>
