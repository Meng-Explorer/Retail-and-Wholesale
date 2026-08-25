<template>
  <main class="auth-page">
    <section class="auth-card">
      <router-link class="back" to="/login"
        >&#8592; Back to sign in</router-link
      >
      <p class="eyebrow">ACCOUNT RECOVERY</p>
      <h1>
        {{
          step === 1 ? "Reset your password" : "Enter your verification code"
        }}
      </h1>
      <p class="muted">
        {{
          step === 1
            ? "We will send a six-digit OTP to your account email."
            : "The code is valid for 10 minutes."
        }}
      </p>
      <form v-if="step === 1" @submit.prevent="sendOtp">
        <label>Email address</label
        ><input
          v-model="email"
          type="email"
          required
          placeholder="you@company.com"
        />
        <button :disabled="loading">
          {{ loading ? "Sending..." : "Send OTP" }} <span>&#8594;</span>
        </button>
      </form>
      <form v-else @submit.prevent="resetPassword">
        <label>Verification code</label
        ><input
          v-model="otp"
          inputmode="numeric"
          maxlength="6"
          required
          placeholder="000000"
        />
        <label>New password</label
        ><input
          v-model="newPassword"
          type="password"
          minlength="8"
          required
          placeholder="At least 8 characters"
        />
        <label>Confirm password</label
        ><input
          v-model="confirmPassword"
          type="password"
          required
          placeholder="Repeat your password"
        />
        <button :disabled="loading">
          {{ loading ? "Updating..." : "Reset password" }} <span>&#8594;</span>
        </button>
      </form>
      <p v-if="notice" class="notice">{{ notice }}</p>
      <p v-if="developmentOtp" class="otp">
        Development OTP: <strong>{{ developmentOtp }}</strong>
      </p>
    </section>
  </main>
</template>
<script setup>
import { ref } from "vue";
import { useAppStore } from "../stores/appStore";
const store = useAppStore();
const step = ref(1);
const email = ref("");
const otp = ref("");
const newPassword = ref("");
const confirmPassword = ref("");
const notice = ref("");
const developmentOtp = ref("");
const loading = ref(false);
async function sendOtp() {
  loading.value = true;
  notice.value = "";
  try {
    const data = await store.requestPasswordReset(email.value);
    developmentOtp.value = data?.developmentOtp || "";
    step.value = 2;
    notice.value = "Check your email for the verification code.";
  } catch (error) {
    notice.value =
      error.response?.data || "Unable to send the verification code.";
  } finally {
    loading.value = false;
  }
}
async function resetPassword() {
  loading.value = true;
  notice.value = "";
  try {
    await store.resetPassword(
      email.value,
      otp.value,
      newPassword.value,
      confirmPassword.value,
    );
    notice.value = "Password reset successfully. You can sign in now.";
    setTimeout(() => (window.location.href = "/login"), 900);
  } catch (error) {
    notice.value = error.response?.data || "Unable to reset your password.";
  } finally {
    loading.value = false;
  }
}
</script>
<style scoped>
.auth-page {
  min-height: 100vh;
  display: grid;
  place-items: center;
  background: #f6f7f3;
  font-family: Manrope, sans-serif;
  color: #17221f;
}
.auth-card {
  width: min(420px, calc(100% - 48px));
}
.back {
  color: #527c6e;
  text-decoration: none;
  font:
    12px "DM Mono",
    monospace;
}
.eyebrow {
  margin-top: 58px;
  color: #497066;
  font:
    11px "DM Mono",
    monospace;
  letter-spacing: 0.16em;
}
.auth-card h1 {
  font-size: 34px;
  letter-spacing: -0.05em;
  margin: 16px 0 8px;
}
.muted {
  color: #7c8983;
  line-height: 1.6;
  margin-bottom: 30px;
}
.auth-card label {
  display: block;
  font:
    600 12px "DM Mono",
    monospace;
  margin: 18px 0 8px;
}
.auth-card input {
  width: 100%;
  box-sizing: border-box;
  height: 48px;
  border: 1px solid #dfe4dc;
  border-radius: 7px;
  padding: 0 14px;
  font: 14px Manrope;
  background: #fff;
}
.auth-card button {
  width: 100%;
  height: 50px;
  border: 0;
  border-radius: 7px;
  margin-top: 24px;
  background: #173b35;
  color: white;
  font-weight: 700;
}
.auth-card button span {
  margin-left: 14px;
  font-size: 18px;
}
.notice {
  padding: 12px;
  background: #fff;
  border: 1px solid #dfe4dc;
  border-radius: 6px;
  color: #527c6e;
  font-size: 12px;
}
.otp {
  color: #8b4c3f;
  font: 12px "DM Mono";
}
</style>
