<script setup lang="ts">
import { RouterView } from 'vue-router'
import { Toaster } from 'vue-sonner'
import 'vue-sonner/style.css'
import NavMenu from './components/NavMenu.vue'
import { toastHost } from './toast/toastHost'
</script>

<template>
  <NavMenu />
  <main class="content">
    <RouterView />
  </main>
  <Teleport :to="toastHost">
    <Toaster position="bottom-right" theme="dark" expand :visible-toasts="5" :style="{ '--width': '420px' }" />
  </Teleport>
</template>

<style scoped>
.content {
  flex: 1;
  display: flex;
  flex-direction: column;
  width: 100%;
}
</style>
