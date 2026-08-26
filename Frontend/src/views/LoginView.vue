<template>
  <main class="min-h-screen bg-[#09090b] flex items-center justify-center relative overflow-hidden font-sans selection:bg-emerald-500/30">
    <!-- Ambient Background Effects -->
    <div class="absolute top-[-10%] left-[-10%] w-[40%] h-[40%] rounded-full bg-emerald-600/20 blur-[120px] pointer-events-none mix-blend-screen animate-pulse"></div>
    <div class="absolute bottom-[-10%] right-[-10%] w-[40%] h-[40%] rounded-full bg-indigo-600/20 blur-[120px] pointer-events-none mix-blend-screen animate-pulse" style="animation-delay: 2s;"></div>

    <div class="relative w-full max-w-md z-10 px-6 sm:px-0">
      <!-- Glassmorphism Card -->
      <div class="backdrop-blur-2xl bg-white/[0.02] border border-white/10 rounded-[2rem] p-8 sm:p-10 shadow-2xl shadow-black/50 overflow-hidden relative">
        
        <!-- Inner subtle gradient line -->
        <div class="absolute top-0 left-0 right-0 h-[1px] bg-gradient-to-r from-transparent via-emerald-500/50 to-transparent opacity-50"></div>

        <div class="text-center mb-10">
          <div class="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-gradient-to-br from-emerald-400 to-indigo-500 mb-6 shadow-[0_0_40px_-10px_rgba(52,211,153,0.5)] transform -rotate-6 hover:rotate-0 transition-transform duration-500">
            <svg class="w-8 h-8 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" />
            </svg>
          </div>
          <h1 class="text-3xl font-extrabold text-white tracking-tight">Nexus Operations</h1>
          <p class="text-zinc-400 mt-2 text-sm font-medium">Enter your credentials to continue</p>
        </div>

        <form @submit.prevent="handleLogin" class="space-y-5">
          <div class="space-y-1.5">
            <label class="text-xs font-bold tracking-wider text-zinc-500 uppercase">Username</label>
            <div class="relative group">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="w-5 h-5 text-zinc-500 group-focus-within:text-emerald-400 transition-colors" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                </svg>
              </div>
              <input 
                v-model="username" 
                type="text" 
                class="block w-full pl-11 pr-4 py-3.5 bg-zinc-900/50 border border-zinc-800 rounded-xl text-white placeholder-zinc-600 focus:ring-2 focus:ring-emerald-500/50 focus:border-emerald-500/50 transition-all duration-300 outline-none" 
                placeholder="admin" 
                required 
              />
            </div>
          </div>

          <div class="space-y-1.5">
            <div class="flex justify-between items-center">
              <label class="text-xs font-bold tracking-wider text-zinc-500 uppercase">Password</label>
              <router-link to="/forgot-password" class="text-xs font-semibold text-emerald-400 hover:text-emerald-300 transition-colors">Forgot password?</router-link>
            </div>
            <div class="relative group">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="w-5 h-5 text-zinc-500 group-focus-within:text-emerald-400 transition-colors" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                </svg>
              </div>
              <input 
                v-model="password" 
                type="password" 
                class="block w-full pl-11 pr-4 py-3.5 bg-zinc-900/50 border border-zinc-800 rounded-xl text-white placeholder-zinc-600 focus:ring-2 focus:ring-emerald-500/50 focus:border-emerald-500/50 transition-all duration-300 outline-none" 
                placeholder="••••••••" 
                required 
              />
            </div>
          </div>

          <!-- Error Alert -->
          <div v-if="message" class="p-4 rounded-xl bg-rose-500/10 border border-rose-500/20 flex items-start backdrop-blur-md">
            <svg class="w-5 h-5 text-rose-400 mt-0.5 mr-3 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
            <p class="text-sm text-rose-200 font-medium leading-relaxed">{{ message }}</p>
          </div>

          <button 
            type="submit" 
            :disabled="isLoading" 
            class="relative w-full flex justify-center py-4 px-4 border border-transparent rounded-xl text-sm font-bold text-white bg-gradient-to-r from-emerald-500 to-indigo-600 hover:from-emerald-400 hover:to-indigo-500 focus:outline-none focus:ring-2 focus:ring-emerald-500/50 shadow-lg shadow-indigo-500/25 transform hover:-translate-y-0.5 transition-all duration-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:transform-none mt-4 overflow-hidden group"
          >
            <span class="absolute inset-0 w-full h-full bg-white/20 -translate-x-full group-hover:translate-x-full transition-transform duration-700 ease-in-out"></span>
            <svg v-if="isLoading" class="animate-spin -ml-1 mr-3 h-5 w-5 text-white" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
            </svg>
            {{ isLoading ? 'Authenticating...' : 'Sign In' }}
          </button>
        </form>
        
        <div class="mt-8 pt-8 border-t border-white/5 relative">
          <div class="absolute -top-3 left-1/2 -translate-x-1/2 bg-[#09090b] px-4 text-xs font-semibold text-zinc-500 uppercase tracking-widest rounded-full border border-white/5 backdrop-blur-xl">
            Or continue with
          </div>
          <div class="grid grid-cols-2 gap-4">
            <button type="button" @click="beginSocialLogin('google')" class="flex items-center justify-center px-4 py-3.5 border border-white/10 rounded-xl bg-white/[0.03] hover:bg-white/[0.08] text-white text-sm font-semibold transition-all duration-300 group">
              <svg class="w-5 h-5 mr-2.5 group-hover:scale-110 transition-transform" viewBox="0 0 24 24">
                <path fill="#4285F4" d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"/>
                <path fill="#34A853" d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"/>
                <path fill="#FBBC05" d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"/>
                <path fill="#EA4335" d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"/>
              </svg>
              Google
            </button>
            <button type="button" @click="beginSocialLogin('facebook')" class="flex items-center justify-center px-4 py-3.5 border border-white/10 rounded-xl bg-white/[0.03] hover:bg-white/[0.08] text-white text-sm font-semibold transition-all duration-300 group">
              <svg class="w-5 h-5 mr-2.5 text-[#1877F2] group-hover:scale-110 transition-transform" fill="currentColor" viewBox="0 0 24 24">
                <path d="M24 12.073c0-6.627-5.373-12-12-12s-12 5.373-12 12c0 5.99 4.388 10.954 10.125 11.854v-8.385H7.078v-3.469h3.047V9.43c0-3.007 1.792-4.669 4.533-4.669 1.312 0 2.686.235 2.686.235v2.953H15.83c-1.491 0-1.956.925-1.956 1.874v2.25h3.328l-.532 3.469h-2.796v8.385C19.612 23.027 24 18.062 24 12.073z"/>
              </svg>
              Facebook
            </button>
          </div>
        </div>
      </div>
      
      <p class="text-center text-zinc-500 mt-8 text-xs font-medium flex items-center justify-center gap-2">
        <span class="w-2 h-2 rounded-full bg-emerald-500/80 animate-pulse"></span>
        Secure connection established
      </p>
    </div>
  </main>
</template>

<script setup>
import { ref } from "vue";
import { useAppStore } from "../stores/appStore";

const store = useAppStore();
const username = ref("admin");
const password = ref("admin123");
const isLoading = ref(false);
const message = ref("");

async function handleLogin() {
  isLoading.value = true;
  message.value = "";
  try {
    await store.login(username.value, password.value);
  } catch (error) {
    if (error.response && error.response.data && error.response.data.message) {
      message.value = error.response.data.message;
    } else {
      message.value = "Unable to connect to the server. Please check the backend connection and try again.";
    }
  } finally {
    isLoading.value = false;
  }
}

function beginSocialLogin(provider) {
  message.value = `${provider === "google" ? "Google" : "Facebook"} sign-in needs its OAuth client ID configured in the frontend environment.`;
}
</script>
