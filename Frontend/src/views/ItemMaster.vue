<template>
  <div class="h-full flex flex-col space-y-6">
    <div class="flex justify-between items-center">
      <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">
        Item Master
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
        Add Item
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
                Category
              </th>
              <th
                class="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
              >
                Base Unit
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
                Loading items...
              </td>
            </tr>
            <tr v-else-if="items.length === 0">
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
                        d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4"
                      ></path>
                    </svg>
                  </div>
                  <p class="text-lg font-medium">No items found</p>
                  <p class="text-sm text-slate-400 mt-1">
                    Get started by adding a new item.
                  </p>
                </div>
              </td>
            </tr>
            <tr
              v-for="item in items"
              :key="item.itemId"
              class="hover:bg-indigo-50/30 transition-colors group"
            >
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-bold text-slate-900"
              >
                {{ item.itemCode }}
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-700"
              >
                {{ item.itemName }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-slate-500">
                <span
                  class="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-bold bg-slate-100 text-slate-600"
                >
                  {{ item.category }}
                </span>
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-slate-500"
              >
                {{ item.baseUnit }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm">
                <span
                  class="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold tracking-wide"
                  :class="
                    item.isActive
                      ? 'bg-emerald-100 text-emerald-800'
                      : 'bg-slate-100 text-slate-600'
                  "
                >
                  <span
                    class="w-1.5 h-1.5 rounded-full mr-2"
                    :class="item.isActive ? 'bg-emerald-500' : 'bg-slate-400'"
                  ></span>
                  {{ item.isActive ? "Active" : "Inactive" }}
                </span>
              </td>
              <td
                class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-3"
              >
                <button
                  @click="openEditModal(item)"
                  class="text-indigo-600 hover:text-indigo-900 transition-colors"
                >
                  Edit & Prices
                </button>
                <button
                  @click="deleteItem(item.itemId)"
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
        class="bg-white rounded-3xl shadow-2xl w-full max-w-3xl overflow-hidden flex flex-col max-h-[90vh] transform transition-all"
      >
        <div
          class="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-slate-50/50 shrink-0"
        >
          <h3 class="text-xl font-bold text-slate-900">
            {{ isEditing ? "Edit Item & Pricing" : "Add Item" }}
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

        <div class="p-8 overflow-y-auto">
          <!-- Item Master Details -->
          <form @submit.prevent="saveItem" class="space-y-5 mb-10">
            <h4
              class="font-bold text-slate-800 border-b border-slate-100 pb-3 text-lg"
            >
              Item Details
            </h4>
            <div class="grid grid-cols-2 gap-5">
              <div>
                <label class="block text-sm font-bold text-slate-700 mb-1.5"
                  >Code</label
                >
                <input
                  v-model="form.itemCode"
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
                  v-model="form.itemName"
                  type="text"
                  required
                  class="input-elegant"
                />
              </div>
            </div>
            <div class="grid grid-cols-2 gap-5">
              <div>
                <label class="block text-sm font-bold text-slate-700 mb-1.5"
                  >Category</label
                >
                <input
                  v-model="form.category"
                  type="text"
                  required
                  class="input-elegant"
                />
              </div>
              <div>
                <label class="block text-sm font-bold text-slate-700 mb-1.5"
                  >Base Unit (e.g. PCS, BOX)</label
                >
                <input
                  v-model="form.baseUnit"
                  type="text"
                  required
                  class="input-elegant"
                />
              </div>
            </div>
            <div>
              <label class="block text-sm font-bold text-slate-700 mb-1.5"
                >Barcode</label
              >
              <input v-model="form.barcode" type="text" class="input-elegant" />
            </div>
            <div
              class="flex items-center justify-between mt-6 p-4 bg-slate-50 rounded-xl border border-slate-100"
            >
              <div class="flex items-center">
                <input
                  v-model="form.isActive"
                  id="isActive"
                  type="checkbox"
                  class="h-5 w-5 text-indigo-600 focus:ring-indigo-500 border-slate-300 rounded transition-colors"
                />
                <label
                  for="isActive"
                  class="ml-3 block text-sm font-bold text-slate-900 cursor-pointer"
                  >Active Item</label
                >
              </div>
              <button
                type="submit"
                class="btn-primary px-6 py-2.5 rounded-xl font-bold"
              >
                Save Item
              </button>
            </div>
          </form>

          <!-- Pricing Section (Only if editing existing item) -->
          <div v-if="isEditing" class="space-y-5">
            <div
              class="flex justify-between items-center border-b border-slate-100 pb-3"
            >
              <h4 class="font-bold text-slate-800 text-lg">Channel Pricing</h4>
            </div>

            <div
              v-if="prices.length > 0"
              class="border border-slate-200 rounded-2xl overflow-hidden shadow-sm"
            >
              <table class="min-w-full divide-y divide-slate-100">
                <thead class="bg-slate-50">
                  <tr>
                    <th
                      class="px-5 py-3 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      Channel
                    </th>
                    <th
                      class="px-5 py-3 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      UoM
                    </th>
                    <th
                      class="px-5 py-3 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      Conv. Fact.
                    </th>
                    <th
                      class="px-5 py-3 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      Price
                    </th>
                    <th
                      class="px-5 py-3 text-left text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      Min Qty
                    </th>
                    <th
                      class="px-5 py-3 text-right text-xs font-bold text-slate-500 uppercase tracking-wider"
                    >
                      Act
                    </th>
                  </tr>
                </thead>
                <tbody class="bg-white divide-y divide-slate-50">
                  <tr
                    v-for="p in prices"
                    :key="p.itemPriceId"
                    class="hover:bg-slate-50/50"
                  >
                    <td class="px-5 py-3 text-sm font-medium">
                      <span
                        class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-bold"
                        :class="
                          p.channelType === 'Wholesale'
                            ? 'bg-purple-100 text-purple-800'
                            : 'bg-blue-100 text-blue-800'
                        "
                      >
                        {{ p.channelType }}
                      </span>
                    </td>
                    <td class="px-5 py-3 text-sm font-medium text-slate-700">
                      {{ p.unitOfMeasure }}
                    </td>
                    <td class="px-5 py-3 text-sm text-slate-600">
                      {{ p.conversionFactor }}
                    </td>
                    <td class="px-5 py-3 text-sm font-bold text-slate-900">
                      ${{ p.price.toFixed(2) }}
                    </td>
                    <td class="px-5 py-3 text-sm text-slate-600">
                      {{ p.minOrderQty }}
                    </td>
                    <td class="px-5 py-3 text-right text-sm">
                      <button
                        @click="deletePrice(p.itemPriceId)"
                        class="text-rose-600 hover:text-rose-900 font-medium"
                      >
                        Del
                      </button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>

            <form
              @submit.prevent="addPrice"
              class="bg-indigo-50/30 p-5 rounded-2xl border border-indigo-100 grid grid-cols-6 gap-3 items-end"
            >
              <div class="col-span-1">
                <label class="block text-xs font-bold text-slate-700 mb-1"
                  >Channel</label
                >
                <select
                  v-model="priceForm.channelType"
                  required
                  class="input-elegant px-3 py-2 text-sm"
                >
                  <option value="Retail">Retail</option>
                  <option value="Wholesale">Wholesale</option>
                </select>
              </div>
              <div class="col-span-1">
                <label class="block text-xs font-bold text-slate-700 mb-1"
                  >UoM</label
                >
                <input
                  v-model="priceForm.unitOfMeasure"
                  type="text"
                  required
                  placeholder="BOX"
                  class="input-elegant px-3 py-2 text-sm"
                />
              </div>
              <div class="col-span-1">
                <label class="block text-xs font-bold text-slate-700 mb-1"
                  >Conv. Fact.</label
                >
                <input
                  v-model.number="priceForm.conversionFactor"
                  type="number"
                  step="0.01"
                  required
                  class="input-elegant px-3 py-2 text-sm"
                />
              </div>
              <div class="col-span-1">
                <label class="block text-xs font-bold text-slate-700 mb-1"
                  >Price</label
                >
                <input
                  v-model.number="priceForm.price"
                  type="number"
                  step="0.01"
                  required
                  class="input-elegant px-3 py-2 text-sm"
                />
              </div>
              <div class="col-span-1">
                <label class="block text-xs font-bold text-slate-700 mb-1"
                  >Min Qty</label
                >
                <input
                  v-model.number="priceForm.minOrderQty"
                  type="number"
                  required
                  class="input-elegant px-3 py-2 text-sm"
                />
              </div>
              <div class="col-span-1">
                <button
                  type="submit"
                  class="w-full py-2 px-3 border border-transparent shadow-sm text-sm font-bold rounded-xl text-white bg-indigo-600 hover:bg-indigo-700 transition-colors"
                >
                  Add
                </button>
              </div>
            </form>
          </div>
          <div
            v-if="!isEditing"
            class="text-sm text-slate-500 font-medium mt-6 bg-amber-50 p-4 rounded-xl border border-amber-100 flex items-center"
          >
            <svg
              class="w-5 h-5 text-amber-500 mr-2"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
              ></path>
            </svg>
            Save the item first to add pricing.
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { api } from "../stores/appStore";

const items = ref([]);
const prices = ref([]);
const isLoading = ref(true);
const isModalOpen = ref(false);
const isEditing = ref(false);
const editId = ref(null);

const defaultForm = {
  itemCode: "",
  itemName: "",
  category: "",
  baseUnit: "",
  barcode: "",
  isActive: true,
};
const form = ref({ ...defaultForm });

const defaultPriceForm = {
  channelType: "Retail",
  unitOfMeasure: "",
  conversionFactor: 1,
  price: 0,
  minOrderQty: 1,
};
const priceForm = ref({ ...defaultPriceForm });

onMounted(async () => {
  await fetchItems();
});

async function fetchItems() {
  isLoading.value = true;
  try {
    const res = await api.get("/Items?pageSize=100");
    items.value = res.data.data.data;
  } catch (error) {
    console.error("Failed to fetch items", error);
  } finally {
    isLoading.value = false;
  }
}

async function fetchPrices(itemId) {
  try {
    const res = await api.get(`/Items/${itemId}/prices`);
    prices.value = res.data.data;
  } catch (error) {
    console.error("Failed to fetch prices", error);
  }
}

function openCreateModal() {
  isEditing.value = false;
  form.value = { ...defaultForm };
  prices.value = [];
  isModalOpen.value = true;
}

async function openEditModal(item) {
  isEditing.value = true;
  editId.value = item.itemId;
  form.value = { ...item };
  await fetchPrices(item.itemId);
  priceForm.value = { ...defaultPriceForm };
  isModalOpen.value = true;
}

function closeModal() {
  isModalOpen.value = false;
}

async function saveItem() {
  try {
    if (isEditing.value) {
      await api.put(`/Items/${editId.value}`, form.value);
      alert("Item details updated");
    } else {
      const res = await api.post("/Items", form.value);
      editId.value = res.data.data.itemId;
      isEditing.value = true;
      alert("Item created. You can now add prices.");
    }
    await fetchItems();
  } catch (error) {
    console.error("Failed to save item", error);
    alert("Error saving item");
  }
}

async function deleteItem(id) {
  if (confirm("Are you sure you want to delete this item?")) {
    try {
      await api.delete(`/Items/${id}`);
      await fetchItems();
    } catch (error) {
      console.error("Failed to delete item", error);
      alert("Error deleting item");
    }
  }
}

async function addPrice() {
  try {
    await api.post(`/Items/${editId.value}/prices`, priceForm.value);
    await fetchPrices(editId.value);
    priceForm.value = { ...defaultPriceForm };
  } catch (error) {
    console.error("Failed to add price", error);
    alert("Error adding price");
  }
}

async function deletePrice(priceId) {
  try {
    await api.delete(`/Items/${editId.value}/prices/${priceId}`);
    await fetchPrices(editId.value);
  } catch (error) {
    console.error("Failed to delete price", error);
    alert("Error deleting price");
  }
}
</script>
