<script setup>
import { ref, onMounted } from 'vue'

const API_URL = 'https://localhost:7183/api'
const orders = ref([])

const fetchOrders = async () => {
  const res = await fetch(`${API_URL}/salesorders`)
  orders.value = await res.json()
}

const confirmOrder = async (id) => {
  const res = await fetch(`${API_URL}/salesorders/confirm/${id}`, { method: 'POST' })
  if (res.ok) {
    alert("Order Dikonfirmasi!");
    fetchOrders();
  } else {
    alert("Gagal: " + await res.text());
  }
}

const rejectOrder = async (id) => {
  // Berikan konfirmasi peringatan sebelum mengeksekusi
  if (!confirm("Apakah Anda yakin ingin menolak pesanan ini?")) return;

  const res = await fetch(`${API_URL}/salesorders/reject/${id}`, { method: 'POST' })
  if (res.ok) {
    alert("Pesanan Ditolak!");
    fetchOrders(); // Refresh tabel
  } else {
    alert("Gagal: " + await res.text());
  }
}

onMounted(fetchOrders)
</script>

<template>
  <div class="card shadow-sm">
    <div class="card-header bg-info text-white">Riwayat Sales Order</div>
    <div class="card-body p-0">
      <table class="table table-striped mb-0">
        <thead>
          <tr>
            <th>Code</th>
            <th>Tanggal</th>
            <th>Status</th>
            <th>Aksi</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="o in orders" :key="o.id">
            <td><strong>{{ o.orderCode }}</strong></td>
            <td>{{ new Date(o.orderDate).toLocaleDateString() }}</td>
            <td>
              <div v-if="o.status === 'Pending'" class="btn-group">
                <button @click="confirmOrder(o.id)" class="btn btn-sm btn-success">
                  Konfirmasi
                </button>
                <button @click="rejectOrder(o.id)" class="btn btn-sm btn-outline-danger">
                  Tolak
                </button>
              </div>
              <span v-else-if="o.status === 'Confirmed'" class="text-success fw-bold">
                <i class="bi bi-check-circle"></i> Selesai
              </span>
              <span v-else class="text-danger fw-bold">
                <i class="bi bi-x-circle"></i> Dibatalkan
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>