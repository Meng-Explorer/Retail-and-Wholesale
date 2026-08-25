<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Customer Ledger</h1>
      <div class="w-72">
        <select v-model="selectedCustomerId" @change="fetchLedger" class="input-elegant py-2.5 px-4 cursor-pointer text-sm font-medium">
          <option :value="null">Select a Customer</option>
          <option v-for="c in customers" :key="c.customerId" :value="c.customerId">
            {{ c.customerName }} ({{ c.customerType === 0 ? 'Retail' : 'Wholesale' }})
          </option>
        </select>
      </div>
    </div>

    <!-- Data Table -->
    <div class="card-elegant flex-1 flex flex-col">
      <div v-if="!selectedCustomerId" class="flex-1 flex flex-col items-center justify-center text-slate-500">
        <div class="h-20 w-20 bg-indigo-50 rounded-full flex items-center justify-center mb-6">
          <svg class="w-10 h-10 text-indigo-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 17v-2m3 2v-4m3 4v-6m2 10H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
        </div>
        <p class="text-xl font-bold text-slate-700">Please select a customer to view their ledger.</p>
        <p class="text-sm text-slate-400 mt-2">Use the dropdown menu above to choose a customer.</p>
      </div>
      <div v-else class="overflow-x-auto flex-1 flex flex-col">
        <div class="p-8 border-b border-slate-100 bg-indigo-900 flex justify-between items-center shrink-0 relative overflow-hidden">
          <!-- Decorative background elements -->
          <div class="absolute top-0 left-0 w-full h-full overflow-hidden opacity-20 pointer-events-none">
            <div class="absolute -top-24 -right-24 w-64 h-64 rounded-full bg-white blur-3xl"></div>
            <div class="absolute top-1/2 left-1/4 w-32 h-32 rounded-full bg-blue-400 blur-2xl"></div>
          </div>
          
          <div class="relative z-10 flex items-center">
            <div class="h-16 w-16 bg-white/10 backdrop-blur-md rounded-2xl flex items-center justify-center text-white mr-5 border border-white/20">
              <span class="text-2xl font-bold">{{ selectedCustomer?.customerName?.charAt(0).toUpperCase() }}</span>
            </div>
            <div>
              <h2 class="text-2xl font-extrabold text-white">{{ selectedCustomer?.customerName }}</h2>
              <div class="flex items-center mt-1 space-x-3">
                <p class="text-sm text-indigo-200 font-medium tracking-wide">CODE: {{ selectedCustomer?.customerCode }}</p>
                <span class="inline-flex items-center px-2 py-0.5 rounded text-[10px] font-bold uppercase tracking-wider bg-white/20 text-white border border-white/10">
                  {{ selectedCustomer?.customerType === 0 ? 'Retail' : 'Wholesale' }}
                </span>
              </div>
            </div>
          </div>
          
          <div v-if="selectedCustomer?.customerType === 1" class="relative z-10 text-right bg-white/10 backdrop-blur-md p-4 rounded-2xl border border-white/20 shadow-xl">
            <p class="text-xs font-bold text-indigo-200 uppercase tracking-wider mb-1">Current Balance</p>
            <p class="text-3xl font-extrabold text-white tracking-tight">${{ selectedCustomer?.currentBalance?.toFixed(2) }}</p>
            <div class="flex items-center justify-end mt-2 space-x-2">
              <div class="h-1.5 w-32 bg-white/20 rounded-full overflow-hidden">
                <div class="h-full bg-emerald-400 rounded-full" :style="{ width: Math.min(100, (selectedCustomer?.currentBalance / selectedCustomer?.creditLimit) * 100) + '%' }"></div>
              </div>
              <p class="text-xs font-medium text-indigo-200">Limit: ${{ selectedCustomer?.creditLimit?.toFixed(2) }}</p>
            </div>
          </div>
        </div>
        
        <table class="min-w-full divide-y divide-slate-100 flex-1">
          <thead class="bg-slate-50/50">
            <tr>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Date</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Order ID</th>
              <th class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Channel</th>
              <th class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider">Total Amount</th>
              <th class="px-6 py-4 text-center text-xs font-bold text-slate-500 uppercase tracking-wider">Status</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-slate-50">
            <tr v-if="isLoading" class="animate-pulse">
              <td colspan="5" class="px-6 py-8 text-center text-slate-400 font-medium">Loading ledger...</td>
            </tr>
            <tr v-else-if="ledger.length === 0">
              <td colspan="5" class="px-6 py-12 text-center text-slate-500">
                <div class="flex flex-col items-center">
                  <div class="h-16 w-16 bg-slate-100 rounded-full flex items-center justify-center mb-4">
                    <svg class="w-8 h-8 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
                  </div>
                  <p class="text-lg font-medium">No orders found for this customer.</p>
                </div>
              </td>
            </tr>
            <tr v-for="l in ledger" :key="l.orderId" class="hover:bg-indigo-50/30 transition-colors group">
              <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-500">
                {{ new Date(l.orderDate).toLocaleDateString() }} <span class="text-xs text-slate-400 ml-1">{{ new Date(l.orderDate).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'}) }}</span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm font-extrabold text-indigo-600">#{{ l.orderId }}</td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span class="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-bold" :class="l.channelType === 0 ? 'bg-blue-50 text-blue-700' : 'bg-purple-50 text-purple-700'">
                  {{ l.channelType === 0 ? 'Retail' : 'Wholesale' }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-right font-extrabold text-slate-900">
                ${{ l.orderDetails?.reduce((sum, d) => sum + d.lineTotal, 0).toFixed(2) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-center">
                <span v-if="l.status === 0" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-amber-100 text-amber-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-amber-500 animate-pulse"></span>
                  Pending
                </span>
                <span v-else-if="l.status === 1" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-emerald-100 text-emerald-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-emerald-500"></span>
                  Confirmed
                </span>
                <span v-else-if="l.status === 2" class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide bg-rose-100 text-rose-800">
                  <span class="w-1.5 h-1.5 rounded-full mr-2 bg-rose-500"></span>
                  Canceled
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>
<script setup>
import { ref, onMounted, computed } from 'vue'
import { api } from '../stores/appStore'

const customers = ref([])
const selectedCustomerId = ref(null)
const ledger = ref([])
const isLoading = ref(false)

const selectedCustomer = computed(() => {
  return customers.value.find(c => c.customerId === selectedCustomerId.value)
})

onMounted(async () => {
  await fetchCustomers()
})

async function fetchCustomers() {
  try {
    const res = await api.get('/Customers?pageSize=500')
    customers.value = res.data.data.data
  } catch (error) {
    console.error('Failed to fetch customers', error)
  }
}

async function fetchLedger() {
  if (!selectedCustomerId.value) {
    ledger.value = []
    return
  }
  
  isLoading.value = true
  try {
    const res = await api.get(`/Reports/customer-ledger/${selectedCustomerId.value}`)
    ledger.value = res.data.data
  } catch (error) {
    console.error('Failed to fetch ledger', error)
    ledger.value = []
  } finally {
    isLoading.value = false
  }
}
</script>

