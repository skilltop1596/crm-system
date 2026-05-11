<template>
  <div class="page-card">
    <div class="page-header">
      <div>
        <h1 class="page-title">权限管理</h1>
        <p class="page-subtitle">管理系统权限</p>
      </div>
      <div class="page-actions">
        <el-radio-group v-model="viewMode" size="default" style="margin-right: 12px;">
          <el-radio-button label="tree">树形视图</el-radio-button>
          <el-radio-button label="table">表格视图</el-radio-button>
        </el-radio-group>
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>
          新增权限
        </el-button>
      </div>
    </div>

    <div class="glass-card" style="padding: 1.5rem;">
      <!-- 树形视图 -->
      <div v-if="viewMode === 'tree'">
        <el-tree
          :data="permissionTree"
          :props="treeProps"
          default-expand-all
          node-key="id"
          ref="treeRef"
        >
          <template #default="{ node, data }">
            <span class="tree-node">
              <el-tag v-if="data.isMenu" type="primary" size="small">{{ data.permissionName }}</el-tag>
              <span v-else>{{ data.permissionName }}</span>
              <span class="node-code">{{ data.permissionCode }}</span>
              <el-button size="mini" @click="handleEdit(data)">编辑</el-button>
              <el-button size="mini" type="danger" @click="handleDelete(data)">删除</el-button>
            </span>
          </template>
        </el-tree>
        <el-empty v-if="permissionTree.length === 0" description="暂无权限数据" />
      </div>

      <!-- 表格视图 -->
      <div v-else>
        <el-table :data="permissionList" border v-loading="loading" class="data-table">
          <el-table-column prop="permissionName" label="权限名称" width="200" />
          <el-table-column prop="permissionCode" label="权限编码" width="200" />
          <el-table-column prop="isMenu" label="是否菜单" width="100">
            <template #default="scope">
              <el-tag :type="scope.row.isMenu ? 'primary' : 'info'" size="small">
                {{ scope.row.isMenu ? '是' : '否' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="sortOrder" label="排序" width="100" />
          <el-table-column prop="permissionDesc" label="描述" />
          <el-table-column label="操作" width="180" fixed="right">
            <template #default="scope">
              <el-button type="primary" link size="small" @click="handleEdit(scope.row)">编辑</el-button>
              <el-button type="danger" link size="small" @click="handleDelete(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-empty v-if="permissionList.length === 0 && !loading" description="暂无权限数据" />
      </div>
    </div>

    <!-- 新增/编辑弹窗 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="500px"
      :close-on-click-modal="false"
      destroy-on-close
      class="glass-modal"
    >
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="权限名称" prop="permissionName">
          <el-input v-model="form.permissionName" placeholder="请输入权限名称" />
        </el-form-item>
        <el-form-item label="权限编码" prop="permissionCode">
          <el-input v-model="form.permissionCode" placeholder="请输入权限编码" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="上级权限" prop="parentId">
          <el-select v-model="form.parentId" placeholder="请选择上级权限" style="width: 100%" clearable>
            <el-option :value="null" label="无（顶级权限）" />
            <el-option
              v-for="item in permissionOptions"
              :key="item.id"
              :label="item.permissionName"
              :value="item.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="是否菜单" prop="isMenu">
          <el-switch v-model="form.isMenu" active-text="是" inactive-text="否" />
        </el-form-item>
        <el-form-item label="排序" prop="sortOrder">
          <el-input-number v-model="form.sortOrder" :min="0" :max="999" style="width: 100%;" />
        </el-form-item>
        <el-form-item label="描述" prop="permissionDesc">
          <el-input v-model="form.permissionDesc" type="textarea" placeholder="请输入权限描述" :rows="3" />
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
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getPermissions, getPermissionTree, createPermission, updatePermission, deletePermission } from '../../api/system'

const viewMode = ref('tree')
const permissionTree = ref([])
const permissionList = ref([])
const loading = ref(false)
const treeRef = ref(null)
const dialogVisible = ref(false)
const dialogTitle = ref('新增权限')
const isEdit = ref(false)
const submitting = ref(false)
const formRef = ref(null)

const form = reactive({
  id: null,
  permissionName: '',
  permissionCode: '',
  parentId: null,
  isMenu: false,
  sortOrder: 0,
  permissionDesc: ''
})

const rules = {
  permissionName: [{ required: true, message: '请输入权限名称', trigger: 'blur' }],
  permissionCode: [{ required: true, message: '请输入权限编码', trigger: 'blur' }]
}

const treeProps = {
  label: 'permissionName',
  children: 'children'
}

const permissionOptions = computed(() => {
  const options = []
  const flatten = (nodes) => {
    for (const node of nodes) {
      if (node.id !== form.id) {
        options.push(node)
      }
      if (node.children && node.children.length > 0) {
        flatten(node.children)
      }
    }
  }
  flatten(permissionTree.value)
  return options
})

const loadPermissions = async () => {
  loading.value = true
  try {
    const [tree, list] = await Promise.all([
      getPermissionTree(),
      getPermissions()
    ])
    permissionTree.value = tree || []
    permissionList.value = list || []
  } catch (error) {
    console.error('加载权限失败:', error)
    ElMessage.error('加载权限失败')
  } finally {
    loading.value = false
  }
}

const handleAdd = () => {
  isEdit.value = false
  dialogTitle.value = '新增权限'
  resetForm()
  dialogVisible.value = true
}

const handleEdit = (data) => {
  isEdit.value = true
  dialogTitle.value = '编辑权限'
  Object.assign(form, {
    id: data.id,
    permissionName: data.permissionName,
    permissionCode: data.permissionCode,
    parentId: data.parentId || null,
    isMenu: data.isMenu || false,
    sortOrder: data.sortOrder || 0,
    permissionDesc: data.permissionDesc || ''
  })
  dialogVisible.value = true
}

const resetForm = () => {
  Object.assign(form, {
    id: null,
    permissionName: '',
    permissionCode: '',
    parentId: null,
    isMenu: false,
    sortOrder: 0,
    permissionDesc: ''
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
          await updatePermission(form)
          ElMessage.success('更新成功')
        } else {
          await createPermission(form)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadPermissions()
      } catch (error) {
        console.error('保存权限失败:', error)
        ElMessage.error('保存权限失败')
      } finally {
        submitting.value = false
      }
    }
  })
}

const handleDelete = async (data) => {
  try {
    await ElMessageBox.confirm('确定要删除此权限吗?', '警告', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    await deletePermission(data.id)
    ElMessage.success('删除成功')
    loadPermissions()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('删除权限失败:', error)
      ElMessage.error('删除权限失败')
    }
  }
}

onMounted(() => {
  loadPermissions()
})
</script>

<style scoped>
.tree-node {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
}

.node-code {
  color: #909399;
  font-size: 12px;
  margin-right: auto;
}
</style>
