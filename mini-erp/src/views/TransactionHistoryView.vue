<script setup>
import { ref, onMounted } from 'vue'

const API_URL = 'https://localhost:7183/api' // Sesuaikan port
const logs = ref([])

const fetchLogs = async () => {
  const res = await fetch(`${API_URL}/transactionlogs`)
  logs.value = await res.json()
}

onMounted(fetchLogs)
</script>

<template>
  <div class="card shadow-sm">
    <div class="card-header bg-secondary text-white d-flex justify-content-between">
      <h5 class="mb-0">Log Transaksi Barang (In/Out)</h5>
      <button @click="fetchLogs" class="btn btn-sm btn-light">Refresh Log</button>
    </div>
    <div class="card-body p-0">
      <table class="table table-striped mb-0">
        <thead class="table-dark">
          <tr>
            <th>Waktu</th>
            <th>Barang</th>
            <th class="text-center">Perubahan</th>
            <th>Referensi / Alasan</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="l in logs" :key="l.id">
            <td><small>{{ new Date(l.createdAt).toLocaleString() }}</small></td>
            <td><strong>[{{ l.productCode }}]</strong> {{ l.productName }}</td>
            <td class="text-center">
              <span :class="l.changeQty > 0 ? 'text-success' : 'text-danger'" class="fw-bold">
                {{ l.changeQty > 0 ? '+' : '' }}{{ l.changeQty }}
              </span>
            </td>
            <td><span class="text-muted small">{{ l.reference }}</span></td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>