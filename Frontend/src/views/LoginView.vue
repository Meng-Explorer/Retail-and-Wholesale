<template>
  <main class="login-shell">
    <section class="login-story" aria-label="Nexus platform introduction">
      <div class="story-grid"></div>
      <div class="story-content">
        <div class="brand-mark"><span></span><span></span><span></span></div>
        <p class="eyebrow">NEXUS / OPERATIONS</p>
        <h1>Every order.<br /><em>In sync.</em></h1>
        <p class="story-copy">
          A calmer command center for the stock, stores, and sales that keep
          your business moving.
        </p>
        <div class="story-note">
          <span class="status-dot"></span> Your operations, in one clear view
        </div>
      </div>
      <div class="story-footer">
        RETAIL + WHOLESALE MANAGEMENT <span>2026</span>
      </div>
    </section>
    <section class="login-panel">
      <div class="login-card">
        <div class="mobile-brand">
          <div class="brand-mark dark">
            <span></span><span></span><span></span>
          </div>
          <strong>NEXUS</strong>
        </div>
        <p class="eyebrow panel-eyebrow">WELCOME BACK</p>
        <h2>Sign in to your workspace</h2>
        <p class="subtitle">Pick up where your team left off.</p>
        <div class="provider-grid">
          <button
            type="button"
            class="provider-button"
            :disabled="isLoading"
            @click="beginSocialLogin('google')"
          >
            <span class="provider-icon google-icon">G</span><span>Google</span>
          </button>
          <button
            type="button"
            class="provider-button"
            :disabled="isLoading"
            @click="beginSocialLogin('facebook')"
          >
            <span class="provider-icon facebook-icon">f</span
            ><span>Facebook</span>
          </button>
        </div>
        <div class="divider"><span>or continue with email</span></div>
        <form @submit.prevent="handleLogin">
          <label for="username">Username</label>
          <input
            id="username"
            v-model="username"
            type="text"
            autocomplete="username"
            required
            placeholder="admin"
          />
          <div class="password-label">
            <label for="password">Password</label
            ><router-link to="/forgot-password">Forgot password?</router-link>
          </div>
          <input
            id="password"
            v-model="password"
            type="password"
            autocomplete="current-password"
            required
            placeholder="Enter your password"
          />
          <p v-if="message" class="form-message">{{ message }}</p>
          <button type="submit" class="submit-button" :disabled="isLoading">
            <span v-if="isLoading" class="spinner"></span
            >{{ isLoading ? "Signing in..." : "Sign in"
            }}<span v-if="!isLoading" class="arrow">&#8594;</span>
          </button>
        </form>
        <p class="security-note">
          <span>&#9679;</span> Secure access to your business data
        </p>
      </div>
    </section>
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
  if (!(await store.login(username.value, password.value)))
    message.value = "That username or password is not recognised.";
  isLoading.value = false;
}

function beginSocialLogin(provider) {
  message.value = `${provider === "google" ? "Google" : "Facebook"} sign-in needs its OAuth client ID configured in the frontend environment.`;
}
</script>

<style scoped>
@import url("https://fonts.googleapis.com/css2?family=DM+Mono:wght@400;500&family=Manrope:wght@400;500;600;700;800&display=swap");
:global(body) {
  margin: 0;
  background: #f6f7f3;
  font-family: "Manrope", sans-serif;
  color: #17221f;
}
.login-shell {
  min-height: 100vh;
  display: grid;
  grid-template-columns: minmax(420px, 0.92fr) 1.08fr;
}
.login-story {
  position: relative;
  overflow: hidden;
  background: #173b35;
  color: #f4f5e9;
  display: flex;
  flex-direction: column;
  padding: clamp(32px, 5vw, 76px);
}
.story-grid {
  position: absolute;
  inset: 0;
  opacity: 0.14;
  background-image:
    linear-gradient(#b5d5c1 1px, transparent 1px),
    linear-gradient(90deg, #b5d5c1 1px, transparent 1px);
  background-size: 68px 68px;
  mask-image: linear-gradient(135deg, black, transparent 75%);
}
.story-grid:after {
  content: "";
  position: absolute;
  width: 520px;
  height: 520px;
  right: -180px;
  bottom: -180px;
  border: 1px solid #c8ddbd;
  border-radius: 50%;
  box-shadow:
    0 0 0 54px #173b35,
    0 0 0 55px #c8ddbd,
    0 0 0 110px #173b35,
    0 0 0 111px #c8ddbd;
  opacity: 0.55;
}
.story-content,
.story-footer {
  position: relative;
  z-index: 1;
}
.brand-mark {
  display: flex;
  align-items: end;
  gap: 4px;
  height: 22px;
  margin-bottom: 42px;
}
.brand-mark span {
  display: block;
  width: 7px;
  background: #d7e97f;
  border-radius: 2px 2px 0 0;
  transform: skew(-20deg);
}
.brand-mark span:nth-child(1) {
  height: 11px;
}
.brand-mark span:nth-child(2) {
  height: 17px;
}
.brand-mark span:nth-child(3) {
  height: 23px;
}
.eyebrow {
  font:
    500 11px "DM Mono",
    monospace;
  letter-spacing: 0.16em;
  color: #d7e97f;
}
.story-content h1 {
  font-size: clamp(48px, 6vw, 84px);
  line-height: 0.98;
  letter-spacing: -0.06em;
  margin: 26px 0;
  font-weight: 700;
}
.story-content h1 em {
  color: #d7e97f;
  font-style: normal;
}
.story-copy {
  max-width: 360px;
  color: #bdcfbf;
  font-size: 16px;
  line-height: 1.7;
}
.story-note {
  margin-top: 64px;
  font-size: 12px;
  color: #d8e4d4;
}
.status-dot,
.security-note span {
  display: inline-block;
  width: 7px;
  height: 7px;
  margin-right: 9px;
  border-radius: 50%;
  background: #d7e97f;
}
.story-footer {
  margin-top: auto;
  font:
    10px "DM Mono",
    monospace;
  letter-spacing: 0.14em;
  color: #9db8a5;
  display: flex;
  justify-content: space-between;
}
.login-panel {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 48px 8%;
}
.login-card {
  width: min(100%, 420px);
}
.mobile-brand {
  display: none;
}
.panel-eyebrow {
  color: #497066;
  margin-bottom: 18px;
}
.login-card h2 {
  margin: 0;
  font-size: 32px;
  letter-spacing: -0.04em;
}
.subtitle {
  color: #7c8983;
  margin: 10px 0 32px;
}
.provider-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}
.provider-button {
  height: 48px;
  border: 1px solid #dfe4dc;
  background: #fff;
  color: #27332f;
  border-radius: 7px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  font: 600 13px "Manrope";
  cursor: pointer;
  transition:
    border-color 0.2s,
    transform 0.2s,
    box-shadow 0.2s;
}
.provider-button:hover {
  border-color: #9aafa1;
  transform: translateY(-1px);
  box-shadow: 0 5px 16px #173b3512;
}
.provider-button:disabled {
  opacity: 0.6;
  cursor: wait;
}
.provider-icon {
  font: 700 18px Georgia;
}
.google-icon {
  color: #4285f4;
}
.facebook-icon {
  color: #1877f2;
  font-family: Arial;
}
.divider {
  display: flex;
  align-items: center;
  gap: 12px;
  color: #a0aaa4;
  font: 10px "DM Mono";
  letter-spacing: 0.04em;
  margin: 30px 0 25px;
}
.divider:before,
.divider:after {
  content: "";
  height: 1px;
  background: #e1e5df;
  flex: 1;
}
.login-card label {
  display: block;
  color: #46544e;
  font: 600 12px "DM Mono";
  margin-bottom: 9px;
}
.login-card input {
  box-sizing: border-box;
  width: 100%;
  height: 48px;
  background: #fff;
  border: 1px solid #dfe4dc;
  border-radius: 7px;
  padding: 0 14px;
  color: #17221f;
  font: 14px "Manrope";
  outline: none;
  margin-bottom: 20px;
  transition:
    border-color 0.2s,
    box-shadow 0.2s;
}
.login-card input:focus {
  border-color: #618d7d;
  box-shadow: 0 0 0 3px #618d7d1c;
}
.password-label {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.password-label a {
  color: #527c6e;
  font: 11px "DM Mono";
  text-decoration: none;
  margin-bottom: 9px;
}
.submit-button {
  width: 100%;
  height: 50px;
  border: 0;
  border-radius: 7px;
  background: #173b35;
  color: #f4f5e9;
  font: 700 14px "Manrope";
  cursor: pointer;
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 14px;
  transition:
    background 0.2s,
    transform 0.2s;
}
.submit-button:hover {
  background: #24584d;
  transform: translateY(-1px);
}
.submit-button:disabled {
  opacity: 0.7;
  cursor: wait;
}
.arrow {
  font-size: 19px;
}
.spinner {
  width: 15px;
  height: 15px;
  border: 2px solid #ffffff66;
  border-top-color: #fff;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}
.form-message {
  color: #8b4c3f;
  background: #fdf1ed;
  border: 1px solid #f1d6ce;
  padding: 11px 13px;
  border-radius: 6px;
  font-size: 12px;
  line-height: 1.4;
}
.security-note {
  color: #9aa59f;
  text-align: center;
  margin-top: 28px;
  font: 10px "DM Mono";
}
.security-note span {
  background: #6e9e83;
  width: 5px;
  height: 5px;
}
@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
@media (max-width: 760px) {
  .login-shell {
    display: block;
  }
  .login-story {
    min-height: 205px;
    padding: 28px 26px;
  }
  .story-content .brand-mark {
    margin-bottom: 20px;
  }
  .story-content h1 {
    font-size: 42px;
    margin: 12px 0 0;
  }
  .story-content h1 br,
  .story-copy,
  .story-note,
  .story-footer,
  .story-content .eyebrow {
    display: none;
  }
  .login-panel {
    padding: 40px 25px 30px;
  }
  .mobile-brand {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 38px;
    font: 700 14px "DM Mono";
    letter-spacing: 0.1em;
  }
  .mobile-brand .brand-mark {
    margin: 0;
  }
  .brand-mark.dark span {
    background: #173b35;
  }
}
</style>
