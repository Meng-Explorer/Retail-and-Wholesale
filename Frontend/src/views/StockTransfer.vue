<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Stock Transfers</h1>
      <button @click="openCreateModal" class="btn-primary px-5 py-2.5 rounded-xl text-sm flex items-center">
        <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
        New Transfer
      </button>
    </div>

    <!-- Data Table -->
    <div class="card-elegant flex-1 flex flex-col">
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-slate-100">
          <thead class="bg-slate-50/50">
            <tr>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Date</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Item</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">From Store</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">To Store</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Qty</th>
              <th class="px-6 py-4 text-center text-xs font-bold text-slate-500 uppercase tracking-wider">Status</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Actions</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-slate-50">
            <tr v-if="isLoading" class="animate-pulse">
              <td colspan="7" class="px-6 py-8 text-center text-slate-400 font-medium">Loading transfers...</td>
            </tr>
            <tr v-else-if="transfers.length === 0">
              <td colspan="7" class="px-6 py-12 text-center text-slate-500">
                <div class="flex flex-col items-center">
                  <div class="h-16 w-16 bg-slate-100 rounded-full flex items-center justify-center mb-4">
                    <svg class="w-8 h-8 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4"></path></svg>
                  </div>
                  <p class="text-lg font-medium">No transfers found</p>
                  <p class="text-sm text-slate-400 mt-1">Start by requesting a new stock transfer.</p>
                </div>
              </td>
            </tr>
            <tr v-for="t in transfers" :key="t.transferId" class="hover:bg-indigo-50/30 transition-colors group">
              <td class="px-6 py-4 whitespace-nowrap text-sm text-slate-500 font-medium">
                {{ new Date(t.requestedDate).toLocaleDateString() }} <span class="text-xs text-slate-400 ml-1">{{ new Date(t.requestedDate).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'}) }}</span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900">{{ t.item?.itemName }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700">{{ t.fromStore?.storeName }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700">
                <div class="flex items-center">
                  <svg class="w-4 h-4 text-slate-400 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8l4 4m0 0l-4 4m4-4H3"></path></svg>
                  {{ t.toStore?.storeName }}
                </div>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-right font-extrabold text-indigo-600">{{ t.qty }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-center">
                <span v-if="t.status === 0" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-amber-100 text-amber-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-amber-500 animate-pulse"></span>
                  Pending
                </span>
                <span v-else-if="t.status === 1" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-blue-100 text-blue-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-blue-500"></span>
                  In Transit
                </span>
                <span v-else-if="t.status === 2" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-emerald-100 text-emerald-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-emerald-500"></span>
                  Received
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-2">
                <button v-if="t.status === 0" @click="shipTransfer(t.transferId)" class="btn-primary px-3 py-1.5 rounded-lg text-xs font-bold shadow-sm inline-flex items-center">
                  Ship <svg class="w-3.5 h-3.5 ml-1.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 8h14M5 8a2 2 0 110-4h14a2 2 0 110 4M5 8v10a2 2 0 002 2h10a2 2 0 002-2V8m-9 4h4"></path></svg>
                </button>
                <button v-if="t.status === 1" @click="receiveTransfer(t.transferId)" class="bg-emerald-500 hover:bg-emerald-600 text-white px-3 py-1.5 rounded-lg text-xs font-bold shadow-sm inline-flex items-center transition-colors">
                  Receive <svg class="w-3.5 h-3.5 ml-1.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Create Transfer Modal -->
    <div v-if="isModalOpen" class="fixed inset-0 bg-slate-900/40 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-3xl shadow-2xl w-full max-w-md overflow-hidden transform transition-all">
        <div class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50">
          <h3 class="text-xl font-bold text-slate-900">Request Stock Transfer</h3>
          <button @click="isModalOpen = false" class="text-slate-400 hover:text-slate-600 transition-colors p-2 hover:bg-slate-100 rounded-full">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        <form @submit.prevent="submitTransfer" class="p-8 space-y-5">
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Item</label>
            <select v-model="form.itemId" required class="input-elegant">
              <option v-for="item in allItems" :key="item.itemId" :value="item.itemId">
                {{ item.itemName }} ({{ item.itemCode }})
              </option>
            </select>
          </div>
          <div class="grid grid-cols-2 gap-5 relative">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5">From Store</label>
              <select v-model="form.fromStoreId" required class="input-elegant">
                <option v-for="store in stores" :key="store.storeId" :value="store.storeId">{{ store.storeName }}</option>
              </select>
            </div>
            <!-- Decorative arrow -->
            <div class="absolute left-1/2 top-1/2 -translate-x-1/2 translate-y-2 h-8 w-8 bg-white border border-slate-200 rounded-full flex items-center justify-center shadow-sm z-10 hidden sm:flex">
              <svg class="w-4 h-4 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14 5l7 7m0 0l-7 7m7-7H3"></path></svg>
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5">To Store</label>
              <select v-model="form.toStoreId" required class="input-elegant">
                <option v-for="store in stores" :key="store.storeId" :value="store.storeId" :disabled="store.storeId === form.fromStoreId">{{ store.storeName }}</option>
              </select>
            </div>
          </div>
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Transfer Quantity</label>
            <input v-model.number="form.qty" type="number" min="1" required class="input-elegant text-lg font-bold">
          </div>
          <div class="pt-6 flex justify-end space-x-3">
            <button type="button" @click="isModalOpen = false" class="btn-secondary px-5 py-2.5 rounded-xl font-semibold">Cancel</button>
            <button type="submit" class="btn-primary px-6 py-2.5 rounded-xl font-bold">Request Transfer</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { api } from '../stores/appStore'

const transfers = ref([])
const stores = ref([])
const allItems = ref([])
const isLoading = ref(true)
const isModalOpen = ref(false)

const form = ref({
  fromStoreId: null,
  toStoreId: null,
  itemId: null,
  qty: 1
})

onMounted(async () => {
  await Promise.all([
    fetchTransfers(),
    fetchStores(),
    fetchAllItems()
  ])
})

async function fetchTransfers() {
  isLoading.value = true
  try {
    const res = await api.get('/Stock/transfers')
    transfers.value = res.data.data
  } catch (error) {
    console.error('Failed to fetch transfers', error)
  } finally {
    isLoading.value = false
  }
}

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

function openCreateModal() {
  form.value = {
    fromStoreId: stores.value.length > 0 ? stores.value[0].storeId : null,
    toStoreId: stores.value.length > 1 ? stores.value[1].storeId : null,
    itemId: allItems.value.length > 0 ? allItems.value[0].itemId : null,
    qty: 1
  }
  isModalOpen.value = true
}

async function submitTransfer() {
  if (form.value.fromStoreId === form.value.toStoreId) {
    alert('Source and destination stores must be different.')
    return
  }
  try {
    await api.post('/Stock/transfer/request', form.value)
    isModalOpen.value = false
    await fetchTransfers()
    alert('Transfer requested successfully')
  } catch (error) {
    console.error('Failed to request transfer', error)
    alert(error.response?.data?.message || 'Error requesting transfer')
  }
}

async function shipTransfer(transferId) {
  if (!confirm('Are you sure you want to ship this transfer?')) return
  try {
    await api.post(`/Stock/transfer/${transferId}/ship`)
    await fetchTransfers()
  } catch (error) {
    console.error('Failed to ship transfer', error)
    alert(error.response?.data?.message || 'Error shipping transfer')
  }
}

async function receiveTransfer(transferId) {
  if (!confirm('Are you sure you want to receive this transfer?')) return
  try {
    await api.post(`/Stock/transfer/${transferId}/receive`)
    await fetchTransfers()
  } catch (error) {
    console.error('Failed to receive transfer', error)
    alert(error.response?.data?.message || 'Error receiving transfer')
  }
}
</script>

