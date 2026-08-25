<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">
        Customer Management
      </h1>
      <button
        @click="openCreateModal"
        class="btn-primary px-5 py-2.5 rounded-xl text-sm flex items-center"
      >
        <svg
          class="w-5 h-5 mr-2"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            stroke-linecap="round"
            stroke-linejoin="round"
            stroke-width="2"
            d="M12 4v16m8-8H4"
          ></path>
        </svg>
        Add Customer
      </button>
    </div>

    <!-- Data Table -->
    <div class="card-elegant flex-1 flex flex-col">
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-slate-100">
          <thead class="bg-slate-50/50">
            <tr>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Code
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Name
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Type
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Balance
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Credit Limit
              </th>
              <th
                class="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Actions
              </th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-slate-50">
            <tr v-if="isLoading" class="animate-pulse">
              <td
                colspan="6"
                class="px-6 py-8 text-center text-slate-400 font-medium"
              >
                Loading customers...
              </td>
            </tr>
            <tr v-else-if="customers.length === 0">
              <td colspan="6" class="px-6 py-12 text-center text-slate-500">
                <div class="flex flex-col items-center">
                  <div
                    class="h-16 w-16 bg-slate-100 rounded-full flex items-center justify-center mb-4"
                  >
                    <svg
                      class="w-8 h-8 text-slate-400"
                      fill="none"
                      stroke="currentColor"
                      viewBox="0 0 24 24"
                    >
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        stroke-width="1.5"
                        d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                      ></path>
                    </svg>
                  </div>
                  <p class="text-lg font-medium">No customers found</p>
                  <p class="text-sm text-slate-400 mt-1">
                    Get started by adding a new customer.
                  </p>
                </div>
              </td>
            </tr>
            <tr
              v-for="c in customers"
              :key="c.customerId"
              class="hover:bg-indigo-50/30 transition-colors group"
            >
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900"
              >
                {{ c.customerCode }}
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700"
              >
                {{ c.customerName }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span
                  class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide"
                  :class="
                    c.customerType === 'Wholesale'
                      ? 'bg-indigo-100 text-indigo-800'
                      : 'bg-emerald-100 text-emerald-800'
                  "
                >
                  {{ c.customerType }}
                </span>
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700"
              >
                ${{ c.currentBalance?.toFixed(2) }}
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-500"
              >
                {{
                  c.customerType === "Wholesale"
                    ? `$${c.creditLimit?.toFixed(2)}`
                    : "—"
                }}
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-3"
              >
                <button
                  @click="openEditModal(c)"
                  class="text-indigo-600 hover:text-indigo-900 transition-colors"
                >
                  Edit
                </button>
                <button
                  @click="deleteCustomer(c.customerId)"
                  class="text-rose-600 hover:text-rose-900 transition-colors"
                >
                  Delete
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Modal Form -->
    <div
      v-if="isModalOpen"
      class="fixed inset-0 bg-slate-900/40 backdrop-blur-sm z-50 flex items-center justify-center p-4"
    >
      <div
        class="bg-white rounded-3xl shadow-2xl w-full max-w-2xl overflow-hidden flex flex-col max-h-[90vh] transform transition-all"
      >
        <div
          class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50 shrink-0"
        >
          <h3 class="text-xl font-bold text-slate-900">
            {{ isEditing ? "Edit Customer" : "Add Customer" }}
          </h3>
          <button
            @click="closeModal"
            class="text-slate-400 hover:text-slate-600 transition-colors p-2 hover:bg-slate-100 rounded-full"
          >
            <svg
              class="w-5 h-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M6 18L18 6M6 6l12 12"
              ></path>
            </svg>
          </button>
        </div>
        <form
          @submit.prevent="saveCustomer"
          class="p-8 overflow-y-auto space-y-5"
        >
          <div class="grid grid-cols-2 gap-5">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Code</label
              >
              <input
                v-model="form.customerCode"
                type="text"
                required
                class="input-elegant"
              />
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Name</label
              >
              <input
                v-model="form.customerName"
                type="text"
                required
                class="input-elegant"
              />
            </div>
          </div>
          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5"
              >Type</label
            >
            <select v-model="form.customerType" class="input-elegant">
              <option value="Retail">Retail</option>
              <option value="Wholesale">Wholesale</option>
            </select>
          </div>

          <div
            class="grid grid-cols-2 gap-5"
            v-if="form.customerType === 'Wholesale'"
          >
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Credit Limit</label
              >
              <input
                v-model.number="form.creditLimit"
                type="number"
                step="0.01"
                class="input-elegant"
              />
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Credit Terms (Days)</label
              >
              <input
                v-model.number="form.creditTerms"
                type="number"
                class="input-elegant"
              />
            </div>
          </div>

          <div class="grid grid-cols-2 gap-5">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Phone</label
              >
              <input v-model="form.phone" type="text" class="input-elegant" />
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Email</label
              >
              <input v-model="form.email" type="email" class="input-elegant" />
            </div>
          </div>

          <div class="grid grid-cols-2 gap-5">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Tax ID</label
              >
              <input v-model="form.taxId" type="text" class="input-elegant" />
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Default Store ID (optional)</label
              >
              <input
                v-model.number="form.defaultStoreId"
                type="number"
                class="input-elegant"
              />
            </div>
          </div>

          <div>
            <label class="block text-sm font-bold text-slate-700 mb-1.5"
              >Address</label
            >
            <textarea
              v-model="form.address"
              rows="2"
              class="input-elegant resize-none"
            ></textarea>
          </div>

          <div
            class="flex items-center mt-6 p-4 bg-slate-50 rounded-xl border border-slate-100"
          >
            <input
              v-model="form.isActive"
              id="isActive"
              type="checkbox"
              class="h-5 w-5 text-indigo-600 focus:ring-indigo-500 border-slate-300 rounded transition-colors"
            />
            <label
              for="isActive"
              class="ml-3 block text-sm font-bold text-slate-900 cursor-pointer"
              >Active Customer</label
            >
          </div>

          <div class="pt-6 flex justify-end space-x-3 shrink-0">
            <button
              type="button"
              @click="closeModal"
              class="btn-secondary px-5 py-2.5 rounded-xl font-semibold"
            >
              Cancel
            </button>
            <button
              type="submit"
              class="btn-primary px-6 py-2.5 rounded-xl font-bold"
            >
              Save Customer
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { api } from "../stores/appStore";

const customers = ref([]);
const isLoading = ref(true);
const isModalOpen = ref(false);
const isEditing = ref(false);
const editId = ref(null);

const defaultForm = {
  customerCode: "",
  customerName: "",
  customerType: "Retail",
  phone: "",
  email: "",
  address: "",
  taxId: "",
  creditLimit: 0,
  creditTerms: 0,
  defaultStoreId: null,
  isActive: true,
};
const form = ref({ ...defaultForm });

onMounted(async () => {
  await fetchCustomers();
});

async function fetchCustomers() {
  isLoading.value = true;
  try {
    const res = await api.get("/Customers?pageSize=100");
    customers.value = res.data.data.data;
  } catch (error) {
    console.error("Failed to fetch customers", error);
  } finally {
    isLoading.value = false;
  }
}

function openCreateModal() {
  isEditing.value = false;
  form.value = { ...defaultForm };
  isModalOpen.value = true;
}

function openEditModal(c) {
  isEditing.value = true;
  editId.value = c.customerId;
  form.value = { ...c };
  isModalOpen.value = true;
}

function closeModal() {
  isModalOpen.value = false;
}

async function saveCustomer() {
  try {
    if (form.value.customerType === "Retail") {
      form.value.creditLimit = 0;
      form.value.creditTerms = 0;
    }

    if (isEditing.value) {
      await api.put(`/Customers/${editId.value}`, form.value);
    } else {
      await api.post("/Customers", form.value);
    }
    closeModal();
    await fetchCustomers();
  } catch (error) {
    console.error("Failed to save customer", error);
    alert("Error saving customer");
  }
}

async function deleteCustomer(id) {
  if (confirm("Are you sure you want to delete this customer?")) {
    try {
      await api.delete(`/Customers/${id}`);
      await fetchCustomers();
    } catch (error) {
      console.error("Failed to delete customer", error);
      alert("Error deleting customer");
    }
  }
}
</script>
