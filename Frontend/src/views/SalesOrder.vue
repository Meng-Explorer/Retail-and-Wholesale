<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Sales Orders</h1>
      <button @click="openCreateModal" class="btn-primary px-5 py-2.5 rounded-xl text-sm flex items-center">
        <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
        New Order
      </button>
    </div>

    <!-- Data Table -->
    <div class="card-elegant flex-1 flex flex-col">
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-slate-100">
          <thead class="bg-slate-50/50">
            <tr>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Order ID</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Date</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Customer</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Store</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Type</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Total</th>
              <th class="px-6 py-4 text-center text-xs font-bold text-slate-500 uppercase tracking-wider">Status</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Actions</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-slate-50">
            <tr v-if="isLoading" class="animate-pulse">
              <td colspan="8" class="px-6 py-8 text-center text-slate-400 font-medium">Loading orders...</td>
            </tr>
            <tr v-else-if="orders.length === 0">
              <td colspan="8" class="px-6 py-12 text-center text-slate-500">
                <div class="flex flex-col items-center">
                  <div class="h-16 w-16 bg-slate-100 rounded-full flex items-center justify-center mb-4">
                    <svg class="w-8 h-8 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"></path></svg>
                  </div>
                  <p class="text-lg font-medium">No orders found</p>
                  <p class="text-sm text-slate-400 mt-1">Start by creating a new sales order.</p>
                </div>
              </td>
            </tr>
            <tr v-for="o in orders" :key="o.orderId" class="hover:bg-indigo-50/30 transition-colors group">
              <td class="px-6 py-4 whitespace-nowrap text-sm font-extrabold text-indigo-600">#{{ o.orderId }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-500">{{ new Date(o.orderDate).toLocaleDateString() }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900">{{ o.customer?.customerName }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700">{{ o.store?.storeName }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span class="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-bold" :class="o.channelType === 0 ? 'bg-blue-50 text-blue-700' : 'bg-purple-50 text-purple-700'">
                  {{ o.channelType === 0 ? 'Retail' : 'Wholesale' }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-right font-extrabold text-slate-900">
                ${{ o.orderDetails?.reduce((sum, d) => sum + d.lineTotal, 0).toFixed(2) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-center">
                <span v-if="o.status === 0" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-amber-100 text-amber-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-amber-500 animate-pulse"></span>
                  Pending
                </span>
                <span v-else-if="o.status === 1" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-emerald-100 text-emerald-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-emerald-500"></span>
                  Confirmed
                </span>
                <span v-else-if="o.status === 2" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-rose-100 text-rose-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-rose-500"></span>
                  Canceled
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-2">
                <button v-if="o.status === 0" @click="confirmOrder(o.orderId)" class="btn-primary px-3 py-1.5 rounded-lg text-xs font-bold shadow-sm inline-flex items-center">
                  Confirm
                </button>
                <button v-if="o.status !== 2" @click="cancelOrder(o.orderId)" class="text-rose-600 hover:text-rose-900 px-2 py-1.5 text-xs font-bold">
                  Cancel
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Create Order Modal -->
    <div v-if="isModalOpen" class="fixed inset-0 bg-slate-900/40 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-3xl shadow-2xl w-full max-w-3xl overflow-hidden flex flex-col max-h-[90vh] transform transition-all">
        <div class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50 shrink-0">
          <h3 class="text-xl font-bold text-slate-900">New Sales Order</h3>
          <button @click="isModalOpen = false" class="text-slate-400 hover:text-slate-600 transition-colors p-2 hover:bg-slate-100 rounded-full">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <div class="p-8 overflow-y-auto space-y-5">
          <div class="grid grid-cols-2 gap-5">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5">Store</label>
              <select v-model="form.storeId" required class="input-elegant">
                <option v-for="store in stores" :key="store.storeId" :value="store.storeId">{{ store.storeName }}</option>
              </select>
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5">Channel Type</label>
              <select v-model.number="form.channelType" required class="input-elegant">
                <option :value="0">Retail</option>
                <option :value="1">Wholesale</option>
              </select>
            </div>
          </div>
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5">Customer</label>
            <select v-model="form.customerId" required class="input-elegant">
              <option v-for="c in customers" :key="c.customerId" :value="c.customerId">{{ c.customerName }} ({{ c.customerType === 0 ? 'Retail' : 'Wholesale' }})</option>
            </select>
          </div>

          <div class="border-t border-slate-100 pt-5 mt-5">
            <div class="flex justify-between items-center mb-4">
              <h4 class="text-lg font-bold text-slate-800">Order Lines</h4>
              <button @click="addLine" type="button" class="btn-secondary px-3 py-1.5 rounded-lg text-sm font-bold flex items-center">
                <svg class="w-4 h-4 mr-1.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                Add Item
              </button>
            </div>
            
            <div class="space-y-3">
              <div v-for="(line, idx) in form.details" :key="idx" class="flex items-end space-x-3 bg-slate-50/80 p-4 rounded-xl border border-slate-100 shadow-sm transition-all hover:shadow-md">
                <div class="flex-1">
                  <label class="block text-xs font-bold text-slate-500 mb-1">Item</label>
                  <select v-model="line.itemId" @change="onItemChange(line)" class="input-elegant py-2 text-sm">
                    <option v-for="item in items" :key="item.itemId" :value="item.itemId">{{ item.itemName }}</option>
                  </select>
                </div>
                <div class="w-48">
                  <label class="block text-xs font-bold text-slate-500 mb-1">Price (UoM)</label>
                  <select v-model="line.priceOption" @change="onPriceOptionChange(line)" class="input-elegant py-2 text-sm">
                    <option v-for="p in itemPrices[line.itemId] || []" :key="p.itemPriceId" :value="`${p.channelType === 'Retail' ? 0 : 1}|${p.unitOfMeasure}`">
                      {{ p.unitOfMeasure }} - ${{ p.price }} ({{ p.channelType }})
                    </option>
                  </select>
                </div>
                <div class="w-28">
                  <label class="block text-xs font-bold text-slate-500 mb-1">Qty</label>
                  <input v-model.number="line.qty" type="number" min="1" class="input-elegant py-2 text-sm font-bold">
                </div>
                <button @click="removeLine(idx)" type="button" class="text-rose-500 hover:text-rose-700 bg-rose-50 hover:bg-rose-100 p-2 rounded-lg transition-colors mb-0.5">
                  <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                </button>
              </div>
            </div>
          </div>
        </div>

        <div class="px-8 py-5 border-t border-slate-100 flex justify-end space-x-3 bg-slate-50/50 shrink-0">
          <button @click="isModalOpen = false" class="btn-secondary px-5 py-2.5 rounded-xl font-semibold">Cancel</button>
          <button @click="submitOrder" :disabled="form.details.length === 0" class="btn-primary px-6 py-2.5 rounded-xl font-bold disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:scale-100">Create Order</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue'
import { api } from '../stores/appStore'

const orders = ref([])
const stores = ref([])
const customers = ref([])
const items = ref([])
const itemPrices = ref({})
const isLoading = ref(true)
const isModalOpen = ref(false)

const form = ref({
  storeId: null,
  customerId: null,
  channelType: 0,
  details: []
})

watch(() => form.value.customerId, (newVal) => {
  if (newVal) {
    const cust = customers.value.find(c => c.customerId === newVal)
    if (cust) {
      form.value.channelType = cust.customerType // 0 or 1
      // Update default prices for existing lines
      form.value.details.forEach(line => {
        setDefaultPriceOption(line)
      })
    }
  }
})

onMounted(async () => {
  await Promise.all([
    fetchOrders(),
    fetchStores(),
    fetchCustomers(),
    fetchItems()
  ])
})

async function fetchOrders() {
  isLoading.value = true
  try {
    const res = await api.get('/Orders')
    orders.value = res.data.data
  } catch (error) {
    console.error('Failed to fetch orders', error)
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

async function fetchCustomers() {
  try {
    const res = await api.get('/Customers?pageSize=500')
    customers.value = res.data.data.data
  } catch (error) {
    console.error('Failed to fetch customers', error)
  }
}

async function fetchItems() {
  try {
    const res = await api.get('/Items?pageSize=500')
    items.value = res.data.data.data
  } catch (error) {
    console.error('Failed to fetch items', error)
  }
}

function openCreateModal() {
  form.value = {
    storeId: stores.value.length > 0 ? stores.value[0].storeId : null,
    customerId: customers.value.length > 0 ? customers.value[0].customerId : null,
    channelType: customers.value.length > 0 ? customers.value[0].customerType : 0,
    details: []
  }
  addLine()
  isModalOpen.value = true
}

async function addLine() {
  const line = {
    itemId: items.value.length > 0 ? items.value[0].itemId : null,
    unitOfMeasure: '',
    channelType: null,
    priceOption: '',
    qty: 1
  }
  form.value.details.push(line)
  if (line.itemId) {
    await fetchPricesForItem(line.itemId)
    setDefaultPriceOption(line)
  }
}

async function onItemChange(line) {
  if (line.itemId) {
    await fetchPricesForItem(line.itemId)
    setDefaultPriceOption(line)
  }
}

async function fetchPricesForItem(itemId) {
  if (itemPrices.value[itemId]) return
  try {
    const res = await api.get(`/Items/${itemId}/prices`)
    itemPrices.value[itemId] = res.data.data
  } catch (error) {
    console.error('Failed to fetch prices for item', itemId, error)
  }
}

function setDefaultPriceOption(line) {
  const prices = itemPrices.value[line.itemId] || []
  if (prices.length > 0) {
    // Try to find a price matching the current channel type
    const channelName = form.value.channelType === 0 ? 'Retail' : 'Wholesale'
    const defaultPrice = prices.find(p => p.channelType === channelName) || prices[0]
    line.priceOption = `${defaultPrice.channelType === 'Retail' ? 0 : 1}|${defaultPrice.unitOfMeasure}`
    onPriceOptionChange(line)
  }
}

function onPriceOptionChange(line) {
  if (line.priceOption) {
    const [cType, uom] = line.priceOption.split('|')
    line.channelType = parseInt(cType)
    line.unitOfMeasure = uom
  }
}

function removeLine(index) {
  form.value.details.splice(index, 1)
}

async function submitOrder() {
  try {
    await api.post('/Orders', form.value)
    isModalOpen.value = false
    await fetchOrders()
    alert('Order created successfully')
  } catch (error) {
    console.error('Failed to create order', error)
    alert(error.response?.data?.message || 'Error creating order. Please ensure prices exist for the selected items and channel.')
  }
}

async function confirmOrder(orderId) {
  if (!confirm('Are you sure you want to confirm this order? Stock will be deducted and wholesale credit checked.')) return
  try {
    await api.post(`/Orders/${orderId}/confirm`)
    await fetchOrders()
  } catch (error) {
    console.error('Failed to confirm order', error)
    alert(error.response?.data?.message || 'Error confirming order')
  }
}

async function cancelOrder(orderId) {
  if (!confirm('Are you sure you want to cancel this order?')) return
  try {
    await api.post(`/Orders/${orderId}/cancel`)
    await fetchOrders()
  } catch (error) {
    console.error('Failed to cancel order', error)
    alert(error.response?.data?.message || 'Error canceling order')
  }
}
</script>

