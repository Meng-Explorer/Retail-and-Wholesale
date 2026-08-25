import { createRouter, createWebHistory } from "vue-router";
import MainLayout from "../layouts/MainLayout.vue";

const routes = [
  {
    path: "/login",
    name: "Login",
    component: () => import("../views/LoginView.vue"),
  },
  {
    path: "/forgot-password",
    name: "ForgotPassword",
    component: () => import("../views/ForgotPasswordView.vue"),
  },
  {
    path: "/",
    component: MainLayout,
    redirect: "/dashboard",
    meta: { requiresAuth: true },
    children: [
      {
        path: "dashboard",
        name: "Dashboard",
        component: () => import("../views/StockDashboard.vue"),
      },
      {
        path: "change-password",
        name: "ChangePassword",
        component: () => import("../views/ChangePasswordView.vue"),
      },
      {
        path: "stores",
        name: "Stores",
        component: () => import("../views/StoreManagement.vue"),
      },
      {
        path: "customers",
        name: "Customers",
        component: () => import("../views/CustomerManagement.vue"),
      },
      {
        path: "items",
        name: "ItemMaster",
        component: () => import("../views/ItemMaster.vue"),
      },
      {
        path: "transfers",
        name: "StockTransfer",
        component: () => import("../views/StockTransfer.vue"),
      },
      {
        path: "sales",
        name: "SalesOrder",
        component: () => import("../views/SalesOrder.vue"),
      },
      {
        path: "reports",
        name: "Reports",
        component: () => import("../views/Reports.vue"),
      },
    ],
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

router.beforeEach((to, from) => {
  const token = localStorage.getItem("token");
  if (to.meta.requiresAuth && !token) {
    return "/login";
  } else if (to.path === "/login" && token) {
    return "/dashboard";
  }
});

export default router;
