<template>
  <div class="document-detail">
    <div class="page-header">
      <h2>文档详情</h2>
      <el-button @click="handleBack">返回</el-button>
    </div>
    
    <el-card v-if="document" class="detail-card">
      <div class="detail-header">
        <div class="document-info">
          <h3>{{ document.documentName }}</h3>
          <span class="document-no">编号: {{ document.documentNo }}</span>
        </div>
        <el-tag type="primary">v{{ document.version }}</el-tag>
      </div>
      
      <div class="detail-content">
        <div class="info-row">
          <span class="label">所属项目:</span>
          <span class="value">{{ document.projectName }}</span>
        </div>
        <div class="info-row">
          <span class="label">功能模块:</span>
          <span class="value">{{ document.moduleName }}</span>
        </div>
        <div class="info-row">
          <span class="label">文档类型:</span>
          <span class="value">{{ document.documentType }}</span>
        </div>
        <div class="info-row">
          <span class="label">文件大小:</span>
          <span class="value">{{ formatFileSize(document.fileSize) }}</span>
        </div>
        <div class="info-row">
          <span class="label">文件类型:</span>
          <span class="value">{{ document.fileType }}</span>
        </div>
        <div class="info-row">
          <span class="label">版本说明:</span>
          <span class="value">{{ document.versionDesc }}</span>
        </div>
        <div class="info-row">
          <span class="label">上传人:</span>
          <span class="value">{{ document.uploader }}</span>
        </div>
        <div class="info-row">
          <span class="label">上传时间:</span>
          <span class="value">{{ document.uploadTime }}</span>
        </div>
      </div>
      
      <div class="version-section" v-if="versions.length > 0">
        <h4>历史版本</h4>
        <el-table :data="versions" border>
          <el-table-column prop="version" label="版本号" />
          <el-table-column prop="versionDesc" label="版本说明" />
          <el-table-column prop="modifier" label="修改人" />
          <el-table-column prop="modifyTime" label="修改时间" />
        </el-table>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getDocumentById, getDocumentVersions } from '../../api/document'

const router = useRouter()

const document = ref(null)
const versions = ref([])

const formatFileSize = (size) => {
  if (size < 1024) return size + ' B'
  if (size < 1024 * 1024) return (size / 1024).toFixed(2) + ' KB'
  return (size / (1024 * 1024)).toFixed(2) + ' MB'
}

const loadDocument = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      document.value = await getDocumentById(id)
    } catch (error) {
      console.error('加载文档失败:', error)
    }
  }
}

const loadVersions = async () => {
  const urlParams = new URLSearchParams(window.location.search)
  const id = urlParams.get('id')
  if (id) {
    try {
      versions.value = await getDocumentVersions(id)
    } catch (error) {
      console.error('加载版本失败:', error)
    }
  }
}

const handleBack = () => {
  router.push('/document')
}

onMounted(() => {
  loadDocument()
  loadVersions()
})
</script>

<style scoped>
.document-detail {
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
  max-width: 800px;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 15px;
  border-bottom: 1px solid #eee;
}

.document-info h3 {
  margin: 0 0 5px 0;
  font-size: 18px;
}

.document-no {
  color: #909399;
  font-size: 14px;
}

.detail-content {
  padding: 10px 0;
  margin-bottom: 20px;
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

.version-section {
  padding-top: 20px;
  border-top: 1px solid #eee;
}

.version-section h4 {
  margin: 0 0 15px 0;
}
</style>