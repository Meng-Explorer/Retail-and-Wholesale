<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Stock Dashboard</h1>
      <div class="flex space-x-3">
        <select v-model="selectedStoreId" @change="fetchStock" class="input-elegant py-2.5 px-4 w-64 cursor-pointer text-sm font-medium">
          <option :value="null">Select a Store</option>
          <option v-for="store in stores" :key="store.storeId" :value="store.storeId">
            {{ store.storeName }} ({{ store.storeCode }})
          </option>
        </select>
        <button @click="openAdjustModal" :disabled="!selectedStoreId" class="btn-primary px-5 py-2.5 rounded-xl text-sm disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:scale-100 flex items-center">
          <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6"></path></svg>
          Adjust Stock
        </button>
      </div>
    </div>

    <!-- Data Table -->
    <div class="card-elegant flex-1 flex flex-col">
      <div v-if="!selectedStoreId" class="flex-1 flex flex-col items-center justify-center text-slate-500">
        <div class="h-20 w-20 bg-indigo-50 rounded-full flex items-center justify-center mb-6">
          <svg class="w-10 h-10 text-indigo-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10"></path></svg>
        </div>
        <p class="text-xl font-bold text-slate-700">Please select a store to view its stock.</p>
        <p class="text-sm text-slate-400 mt-2">Use the dropdown menu above to choose a store.</p>
      </div>
      <div v-else class="overflow-x-auto">
        <table class="min-w-full divide-y divide-slate-100">
          <thead class="bg-slate-50/50">
            <tr>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Item Code</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Item Name</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Category</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Qty On Hand</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Reorder Level</th>
              <th class="px-6 py-4 text-center text-xs font-bold text-slate-500 uppercase tracking-wider">Status</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-slate-50">
            <tr v-if="isLoading" class="animate-pulse">
              <td colspan="6" class="px-6 py-8 text-center text-slate-400 font-medium">Loading stock...</td>
            </tr>
            <tr v-else-if="stock.length === 0">
              <td colspan="6" class="px-6 py-12 text-center text-slate-500 font-medium">
                No stock records found for this store.
              </td>
            </tr>
            <tr v-for="s in stock" :key="s.itemId" class="hover:bg-indigo-50/30 transition-colors group">
              <td class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900">{{ s.item?.itemCode || 'Unknown' }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700">{{ s.item?.itemName || 'Unknown' }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-slate-500">
                <span class="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-bold bg-slate-100 text-slate-600">
                  {{ s.item?.category || 'N/A' }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-right">
                <span class="font-extrabold text-base" :class="s.qtyOnHand <= s.reorderLevel ? 'text-rose-600' : 'text-slate-900'">
                  {{ s.qtyOnHand }}
                </span>
                <span class="text-xs font-medium text-slate-400 ml-1">{{ s.item?.baseUnit }}</span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-500 text-right">{{ s.reorderLevel }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-center">
                <span v-if="s.qtyOnHand <= s.reorderLevel" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-rose-100 text-rose-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-rose-500"></span>
                  Low Stock
                </span>
                <span v-else class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-emerald-100 text-emerald-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-emerald-500"></span>
                  Optimal
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Adjust Stock Modal -->
    <div v-if="isAdjustModalOpen" class="fixed inset-0 bg-slate-900/40 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-3xl shadow-2xl w-full max-w-md overflow-hidden transform transition-all">
        <div class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50">
          <h3 class="text-xl font-bold text-slate-900">Adjust Stock</h3>
          <button @click="isAdjustModalOpen = false" class="text-slate-400 hover:text-slate-600 transition-colors p-2 hover:bg-slate-100 rounded-full">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        <form @submit.prevent="submitAdjustment" class="p-8 space-y-5">
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Item</label>
            <select v-model="adjustForm.itemId" required class="input-elegant">
              <option v-for="item in allItems" :key="item.itemId" :value="item.itemId">
                {{ item.itemName }} ({{ item.itemCode }})
              </option>
            </select>
          </div>
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Adjustment Qty <span class="text-slate-400 font-normal">(use negative to reduce)</span></label>
            <input v-model.number="adjustForm.qty" type="number" required class="input-elegant">
          </div>
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Reason / Reference</label>
            <input v-model="adjustForm.reason" type="text" required class="input-elegant">
          </div>
          <div class="pt-6 flex justify-end space-x-3">
            <button type="button" @click="isAdjustModalOpen = false" class="btn-secondary px-5 py-2.5 rounded-xl font-semibold">Cancel</button>
            <button type="submit" class="btn-primary px-6 py-2.5 rounded-xl font-bold">Submit</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { api } from '../stores/appStore'

const stores = ref([])
const allItems = ref([])
const selectedStoreId = ref(null)
const stock = ref([])
const isLoading = ref(false)
const isAdjustModalOpen = ref(false)

const adjustForm = ref({
  storeId: null,
  itemId: null,
  qty: 0,
  reason: ''
})

onMounted(async () => {
  await fetchStores()
  await fetchAllItems()
})

async function fetchStores() {
  try {
    const res = await api.get('/Stores?pageSize=100')
    stores.value = res.data.data.data
  } catch (error) {
    console.error('Failed to fetch stores', error)
  }
}

async function fetchAllItems() {
  try {
    const res = await api.get('/Items?pageSize=500')
    allItems.value = res.data.data.data
  } catch (error) {
    console.error('Failed to fetch items', error)
  }
}

async function fetchStock() {
  if (!selectedStoreId.value) {
    stock.value = []
    return
  }
  
  isLoading.value = true
  try {
    const res = await api.get(`/Stock/${selectedStoreId.value}`)
    stock.value = res.data.data || []
  } catch (error) {
    console.error('Failed to fetch stock', error)
    stock.value = []
  } finally {
    isLoading.value = false
  }
}

function openAdjustModal() {
  if (!selectedStoreId.value) return
  adjustForm.value = {
    storeId: selectedStoreId.value,
    itemId: allItems.value.length > 0 ? allItems.value[0].itemId : null,
    qty: 0,
    reason: ''
  }
  isAdjustModalOpen.value = true
}

async function submitAdjustment() {
  try {
    await api.post('/Stock/adjust', {
      storeId: adjustForm.value.storeId,
      itemId: adjustForm.value.itemId,
      qty: adjustForm.value.qty,
      reason: adjustForm.value.reason
    })
    isAdjustModalOpen.value = false
    await fetchStock()
    alert('Stock adjusted successfully')
  } catch (error) {
    console.error('Failed to adjust stock', error)
    alert(error.response?.data?.message || 'Error adjusting stock')
  }
}
</script>

