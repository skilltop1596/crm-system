<template>
  <div class="customer-detail">
    <div class="page-header">
      <h2>客户详情</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-card v-if="customer" class="detail-card">
      <div class="detail-header">
        <div class="customer-info">
          <h3>{{ customer.customerName }}</h3>
          <span class="customer-no">编号: {{ customer.customerNo }}</span>
        </div>
        <el-tag :type="getLevelType(customer.customerLevel)">{{ customer.customerLevel }}级客户</el-tag>
      </div>
      
      <div class="detail-content">
        <div class="info-row">
          <span class="label">联系人:</span>
          <span class="value">{{ customer.contactName }}</span>
        </div>
        <div class="info-row">
          <span class="label">联系电话:</span>
          <span class="value">{{ customer.phone }}</span>
        </div>
        <div class="info-row">
          <span class="label">邮箱:</span>
          <span class="value">{{ customer.email }}</span>
        </div>
        <div class="info-row">
          <span class="label">地址:</span>
          <span class="value">{{ customer.address }}</span>
        </div>
        <div class="info-row">
          <span class="label">行业:</span>
          <span class="value">{{ customer.industry }}</span>
        </div>
        <div class="info-row">
          <span class="label">来源:</span>
          <span class="value">{{ customer.source }}</span>
        </div>
        <div class="info-row">
          <span class="label">备注:</span>
          <span class="value">{{ customer.remark }}</span>
        </div>
        <div class="info-row">
          <span class="label">创建时间:</span>
          <span class="value">{{ customer.createTime }}</span>
        </div>
      </div>
    </el-card>
    
    <div class="follow-section">
      <div class="section-header">
        <h3>跟进记录</h3>
        <el-button type="primary" size="small" @click="handleAddFollow">添加跟进</el-button>
      </div>
      
      <el-table :data="followRecords" border>
        <el-table-column prop="followType" label="跟进类型" />
        <el-table-column prop="content" label="跟进内容" />
        <el-table-column prop="nextFollowTime" label="下次跟进时间" />
        <el-table-column prop="creater" label="跟进人" />
        <el-table-column prop="createTime" label="跟进时间" />
      </el-table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getCustomerById } from '../../api/customer'
import { getFollowRecords } from '../../api/customer'

const router = useRouter()

const customer = ref(null)
const followRecords = ref([])

const getLevelType = (level) => {
  const types = {
    'A': 'danger',
    'B': 'warning',
    'C': 'info',
    'D': 'default'
  }
  return types[level] || 'default'
}

const loadCustomer = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      customer.value = await getCustomerById(id)
    } catch (error) {
      console.error('加载客户失败:', error)
    }
  }
}

const loadFollowRecords = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      followRecords.value = await getFollowRecords({ customerId: id })
    } catch (error) {
      console.error('加载跟进记录失败:', error)
    }
  }
}

const handleBack = () => {
  router.push('/customer')
}

const handleAddFollow = () => {
  router.push('/follow-record')
}

onMounted(() => {
  loadCustomer()
  loadFollowRecords()
})
</script>

<style scoped>
.customer-detail {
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
  margin-bottom: 20px;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 15px;
  border-bottom: 1px solid #eee;
}

.customer-info h3 {
  margin: 0 0 5px 0;
  font-size: 18px;
}

.customer-no {
  color: #909399;
  font-size: 14px;
}

.detail-content {
  padding: 10px 0;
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

.follow-section {
  background: #fff;
  border-radius: 8px;
  padding: 20px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.section-header h3 {
  margin: 0;
  font-size: 16px;
}
</style>