<template>
  <section class="password-page">
    <div class="password-card">
      <p class="eyebrow">SECURITY</p>
      <h1>Change password</h1>
      <p class="muted">Use a strong password your team can trust.</p>
      <form @submit.prevent="submit">
        <label>Current password</label
        ><input v-model="currentPassword" type="password" required />
        <label>New password</label
        ><input v-model="newPassword" type="password" minlength="8" required />
        <label>Confirm new password</label
        ><input v-model="confirmPassword" type="password" required />
        <p v-if="notice" class="notice">{{ notice }}</p>
        <button :disabled="loading">
          {{ loading ? "Saving..." : "Update password" }}
        </button>
      </form>
    </div>
  </section>
</template>
<script setup>
import { ref } from "vue";
import { useAppStore } from "../stores/appStore";
const store = useAppStore();
const currentPassword = ref("");
const newPassword = ref("");
const confirmPassword = ref("");
const notice = ref("");
const loading = ref(false);
async function submit() {
  loading.value = true;
  notice.value = "";
  try {
    await store.changePassword(
      currentPassword.value,
      newPassword.value,
      confirmPassword.value,
    );
    notice.value = "Password changed successfully.";
    currentPassword.value = "";
    newPassword.value = "";
    confirmPassword.value = "";
  } catch (error) {
    notice.value = error.response?.data || "Unable to change password.";
  } finally {
    loading.value = false;
  }
}
</script>
<style scoped>
.password-page {
  padding: 28px;
  font-family: Manrope, sans-serif;
}
.password-card {
  max-width: 520px;
  background: #fff;
  border: 1px solid #e1e5df;
  border-radius: 8px;
  padding: 32px;
}
.eyebrow {
  color: #497066;
  font:
    11px "DM Mono",
    monospace;
  letter-spacing: 0.16em;
}
.password-card h1 {
  margin: 12px 0 8px;
  font-size: 30px;
}
.muted {
  color: #7c8983;
}
.password-card label {
  display: block;
  margin: 20px 0 8px;
  font-size: 12px;
  font-weight: 700;
}
.password-card input {
  width: 100%;
  box-sizing: border-box;
  height: 46px;
  padding: 0 12px;
  border: 1px solid #dfe4dc;
  border-radius: 6px;
}
.password-card button {
  margin-top: 24px;
  padding: 13px 18px;
  border: 0;
  border-radius: 6px;
  background: #173b35;
  color: #fff;
  font-weight: 700;
}
.notice {
  color: #527c6e;
  font-size: 13px;
}
</style>
