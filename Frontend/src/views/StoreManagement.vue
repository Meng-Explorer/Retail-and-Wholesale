<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">
        Store Management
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
        Add Store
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
                Location
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Status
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
                Loading stores...
              </td>
            </tr>
            <tr v-else-if="stores.length === 0">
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
                        d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4"
                      ></path>
                    </svg>
                  </div>
                  <p class="text-lg font-medium">No stores found</p>
                  <p class="text-sm text-slate-400 mt-1">
                    Get started by adding a new store.
                  </p>
                </div>
              </td>
            </tr>
            <tr
              v-for="store in stores"
              :key="store.storeId"
              class="hover:bg-indigo-50/30 transition-colors group"
            >
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900"
              >
                {{ store.storeCode }}
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700"
              >
                {{ store.storeName }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span
                  class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide"
                  :class="getTypeBadgeClass(store.storeType)"
                >
                  {{ formatStoreType(store.storeType) }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-slate-500">
                {{ store.province || "—" }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span
                  class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide"
                  :class="
                    store.isActive
                      ? 'bg-emerald-100 text-emerald-800'
                      : 'bg-slate-100 text-slate-600'
                  "
                >
                  <span
                    class="w-1.5 h-1.5 rounded-full mr-2"
                    :class="store.isActive ? 'bg-emerald-500' : 'bg-slate-400'"
                  ></span>
                  {{ store.isActive ? "Active" : "Inactive" }}
                </span>
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-3"
              >
                <button
                  @click="openEditModal(store)"
                  class="text-indigo-600 hover:text-indigo-900 transition-colors"
                >
                  Edit
                </button>
                <button
                  @click="deleteStore(store.storeId)"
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
        class="bg-white rounded-3xl shadow-2xl w-full max-w-lg overflow-hidden transform transition-all"
      >
        <div
          class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50"
        >
          <h3 class="text-xl font-bold text-slate-900">
            {{ isEditing ? "Edit Store" : "Add Store" }}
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
        <form @submit.prevent="saveStore" class="p-8 space-y-5">
          <div class="grid grid-cols-2 gap-5">
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Code</label
              >
              <input
                v-model="form.storeCode"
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
                v-model="form.storeName"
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
            <select v-model="form.storeType" class="input-elegant">
              <option value="RetailOutlet">Retail Outlet</option>
              <option value="WholesaleDepot">Wholesale Depot</option>
              <option value="Warehouse">Warehouse</option>
            </select>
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
                >Province</label
              >
              <input
                v-model="form.province"
                type="text"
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
              >Active Store</label
            >
          </div>
          <div class="pt-6 flex justify-end space-x-3">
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
              Save Store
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

const stores = ref([]);
const isLoading = ref(true);
const isModalOpen = ref(false);
const isEditing = ref(false);
const editId = ref(null);

const defaultForm = {
  storeCode: "",
  storeName: "",
  storeType: "RetailOutlet",
  address: "",
  province: "",
  phone: "",
  isActive: true,
};
const form = ref({ ...defaultForm });

onMounted(async () => {
  await fetchStores();
});

async function fetchStores() {
  isLoading.value = true;
  try {
    const res = await api.get("/Stores?pageSize=100");
    stores.value = res.data.data.data;
  } catch (error) {
    console.error("Failed to fetch stores", error);
  } finally {
    isLoading.value = false;
  }
}

function openCreateModal() {
  isEditing.value = false;
  form.value = { ...defaultForm };
  isModalOpen.value = true;
}

function openEditModal(store) {
  isEditing.value = true;
  editId.value = store.storeId;
  form.value = { ...store };
  isModalOpen.value = true;
}

function closeModal() {
  isModalOpen.value = false;
}

async function saveStore() {
  try {
    if (isEditing.value) {
      await api.put(`/Stores/${editId.value}`, form.value);
    } else {
      await api.post("/Stores", form.value);
    }
    closeModal();
    await fetchStores();
  } catch (error) {
    console.error("Failed to save store", error);
    alert("Error saving store");
  }
}

async function deleteStore(id) {
  if (confirm("Are you sure you want to delete this store?")) {
    try {
      await api.delete(`/Stores/${id}`);
      await fetchStores();
    } catch (error) {
      console.error("Failed to delete store", error);
      alert("Error deleting store");
    }
  }
}

function formatStoreType(type) {
  const map = {
    RetailOutlet: "Retail",
    WholesaleDepot: "Wholesale",
    Warehouse: "Warehouse",
  };
  return map[type] || type;
}

function getTypeBadgeClass(type) {
  if (type === "RetailOutlet") return "bg-purple-100 text-purple-800";
  if (type === "WholesaleDepot") return "bg-orange-100 text-orange-800";
  return "bg-blue-100 text-blue-800";
}
</script>
