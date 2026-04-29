<template>
  <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4 shadow">
    <div class="container">
      <router-link class="navbar-brand d-flex align-items-center" to="/">
        <span class="fs-4 fw-bold">Joko ERP</span>
      </router-link>
      
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
        <span class="navbar-toggler-icon"></span>
      </button>

      <div class="collapse navbar-collapse" id="navbarNav">
        <ul class="navbar-nav ms-auto">
          <li class="nav-item">
            <router-link class="nav-link" to="/">
              <i class="bi bi-box-seam"></i> Inventory
            </router-link>
          </li>
          <li class="nav-item">
            <router-link class="nav-link" to="/create-order">
              <i class="bi bi-plus-circle"></i> Buat Order
            </router-link>
          </li>
          <li class="nav-item">
            <router-link class="nav-link" to="/orders">
              <i class="bi bi-receipt"></i> Riwayat Order
            </router-link>
          </li>
          <li class ="nav-item">
            <router-link class="nav-link" to="/history">
              <i class="bi bi-clock-history"></i> Riwayat Transaksi
            </router-link>
          </li>>
        </ul>
      </div>
    </div>
  </nav>

  <div class="container">
    <router-view v-slot="{ Component }">
      <transition name="fade" mode="out-in">
        <component :is="Component" />
      </transition>
    </router-view>
  </div>

  <footer class="text-center mt-5 py-4 text-muted border-top">
    &copy; 2026 - Mini ERP System for Joko
  </footer>
</template>

<script setup>
// Di App.vue yang baru, kita tidak butuh banyak logic 
// karena logic sudah pindah ke masing-masing file di folder views/
</script>

<style>
/* CSS Global yang simpel untuk layout */
body {
  background-color: #f4f7f6;
}

/* Style untuk menu yang sedang aktif (halaman yang dibuka) */
.nav-link.router-link-active {
  color: #fff !important;
  font-weight: bold;
  border-bottom: 2px solid #0d6efd;
}

/* Efek transisi halus saat pindah halaman */
.fade-enter-active, .fade-leave-active {
  transition: opacity 0.2s ease;
}
.fade-enter-from, .fade-leave-to {
  opacity: 0;
}
</style>