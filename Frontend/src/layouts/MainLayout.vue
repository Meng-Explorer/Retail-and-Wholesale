<template>
  <div class="min-h-screen bg-slate-50 flex overflow-hidden">
    <!-- Sidebar -->
    <aside
      class="w-72 bg-slate-900 text-white flex flex-col relative z-20 shadow-2xl"
    >
      <!-- Decorative gradient blob inside sidebar -->
      <div
        class="absolute top-0 left-0 w-full h-48 bg-gradient-to-b from-indigo-500/20 to-transparent pointer-events-none"
      ></div>

      <div class="p-8 border-b border-white/5 relative">
        <h2
          class="text-3xl font-extrabold tracking-tight text-transparent bg-clip-text bg-gradient-to-r from-indigo-400 to-purple-400"
        >
          Nexus<span class="text-white">.</span>
        </h2>
      </div>

      <nav class="flex-1 py-6 px-4 space-y-1 overflow-y-auto">
        <router-link
          to="/dashboard"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"
            ></path>
          </svg>
          Dashboard
        </router-link>
        <router-link
          to="/sales"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"
            ></path>
          </svg>
          Sales Orders
        </router-link>
        <router-link
          to="/transfers"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4"
            ></path>
          </svg>
          Stock Transfers
        </router-link>

        <div
          class="pt-6 pb-2 px-4 text-xs font-bold text-slate-500 uppercase tracking-widest"
        >
          Master Data
        </div>
        <router-link
          to="/items"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4"
            ></path>
          </svg>
          Items
        </router-link>
        <router-link
          to="/stores"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4"
            ></path>
          </svg>
          Stores
        </router-link>
        <router-link
          to="/customers"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"
            ></path>
          </svg>
          Customers
        </router-link>

        <div
          class="pt-6 pb-2 px-4 text-xs font-bold text-slate-500 uppercase tracking-widest"
        >
          Insights
        </div>
        <router-link
          to="/reports"
          class="flex items-center px-4 py-3 rounded-xl text-slate-300 hover:text-white hover:bg-white/5 transition-all group"
          active-class="bg-gradient-to-r from-indigo-500/20 to-purple-500/10 text-white border-l-4 border-indigo-400 font-medium shadow-inner"
        >
          <svg
            class="w-5 h-5 mr-3 opacity-70 group-hover:opacity-100 transition-opacity"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"
            ></path>
          </svg>
          Reports
        </router-link>
      </nav>
    </aside>

    <!-- Main Content -->
    <main class="flex-1 flex flex-col h-screen overflow-hidden relative">
      <!-- Top header -->
      <header
        class="glass sticky top-0 h-20 flex items-center justify-between px-10 z-10 rounded-b-3xl mx-4 mt-4 mb-2"
      >
        <h1 class="text-2xl font-bold text-slate-800">{{ $route.name }}</h1>
        <div class="flex items-center space-x-6">
          <div class="text-right hidden sm:block">
            <p class="text-sm font-bold text-slate-900">Admin User</p>
            <p class="text-xs font-medium text-indigo-600">Administrator</p>
          </div>
          <router-link
            to="/change-password"
            class="text-xs font-semibold text-slate-600 hover:text-indigo-600"
            >Change password</router-link
          >
          <button
            type="button"
            class="text-xs font-semibold text-rose-600 hover:text-rose-700"
            @click="store.logout"
          >
            Log out
          </button>
          <div
            class="h-10 w-10 rounded-xl bg-gradient-to-br from-indigo-500 to-purple-600 flex items-center justify-center text-white font-bold shadow-lg shadow-indigo-500/30 transform hover:scale-105 transition-all cursor-pointer"
          >
            A
          </div>
        </div>
      </header>

      <!-- Content Area -->
      <div class="flex-1 overflow-auto p-4 sm:p-8">
        <div class="max-w-7xl mx-auto h-full">
          <router-view v-slot="{ Component }">
            <transition name="fade" mode="out-in">
              <component :is="Component" />
            </transition>
          </router-view>
        </div>
      </div>
    </main>
  </div>
</template>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition:
    opacity 0.2s ease,
    transform 0.2s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
  transform: translateY(10px);
}
</style>

<script setup>
import { useRoute } from "vue-router";
import { useAppStore } from "../stores/appStore";
const route = useRoute();
const store = useAppStore();
</script>
