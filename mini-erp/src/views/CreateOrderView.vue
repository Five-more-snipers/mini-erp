<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const API_URL = 'https://localhost:7183/api' // Sesuaikan port kamu

const products = ref([])
const selectedProductId = ref('')
const selectedQty = ref(1)
const draftItems = ref([])

const fetchProducts = async () => {
  const res = await fetch(`${API_URL}/products`)
  products.value = await res.json()
}

const addToDraft = () => {
  const product = products.value.find(p => p.id == selectedProductId.value)
  if (!product || selectedQty.value < 1) return

  // LOGIKA BARU: Cek apakah barang sudah ada di draft
  const existingItem = draftItems.value.find(i => i.productId === product.id)
  
  if (existingItem) {
    // Jika ada, tambahkan Qty-nya
    existingItem.quantity += selectedQty.value
  } else {
    // Jika tidak ada, buat baris baru
    draftItems.value.push({
      productId: product.id,
      productName: product.name,
      quantity: selectedQty.value,
      unitPrice: product.price
    })
  }
  
  // Reset input dropdown
  selectedProductId.value = ''
  selectedQty.value = 1
}

// LOGIKA BARU: Ubah Qty langsung dari tabel
const adjustQty = (index, amount) => {
  const item = draftItems.value[index]
  if (item.quantity + amount > 0) {
    item.quantity += amount
  }
}

const submitOrder = async () => {
  const payload = {
    orderCode: "AUTO", // String bebas, akan ditimpa oleh backend .NET
    status: "Pending",
    items: draftItems.value.map(i => ({ productId: i.productId, quantity: i.quantity, unitPrice: i.unitPrice }))
  }

  const res = await fetch(`${API_URL}/salesorders`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  })

  if (res.ok) {
    alert("Sales Order Berhasil Dibuat!")
    router.push('/orders')
  }
}

onMounted(fetchProducts)
</script>

<template>
  <div class="card shadow-sm border-primary">
    <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
      <h5 class="mb-0">Form Sales Order Baru</h5>
      <span class="badge bg-light text-primary">Kode Order Otomatis</span>
    </div>
    <div class="card-body">
      <div class="row g-3 mb-4">
        <div class="col-md-6">
          <label class="form-label">Pilih Produk</label>
          <select v-model="selectedProductId" class="form-select">
            <option value="">-- Pilih Barang --</option>
            <option v-for="p in products" :key="p.id" :value="p.id">{{ p.name }} (Stok: {{ p.stockQty }})</option>
          </select>
        </div>
        <div class="col-md-3">
          <label class="form-label">Jumlah</label>
          <input v-model="selectedQty" type="number" class="form-control" min="1">
        </div>
        <div class="col-md-3 d-flex align-items-end">
          <button @click="addToDraft" class="btn btn-outline-primary w-100" :disabled="!selectedProductId">
            Tambah Item
          </button>
        </div>
      </div>

      <table class="table align-middle" v-if="draftItems.length > 0">
        <thead class="table-dark">
          <tr>
            <th>Item</th>
            <th class="text-center">Qty</th>
            <th>Harga Satuan</th>
            <th>Total</th>
            <th class="text-center">Aksi</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in draftItems" :key="index">
            <td>{{ item.productName }}</td>
            <td class="text-center">
              <div class="btn-group btn-group-sm">
                <button @click="adjustQty(index, -1)" class="btn btn-light border">-</button>
                <span class="btn border-top border-bottom disabled px-3">{{ item.quantity }}</span>
                <button @click="adjustQty(index, 1)" class="btn btn-light border">+</button>
              </div>
            </td>
            <td>Rp {{ item.unitPrice.toLocaleString() }}</td>
            <td><strong>Rp {{ (item.quantity * item.unitPrice).toLocaleString() }}</strong></td>
            <td class="text-center">
              <button @click="draftItems.splice(index, 1)" class="btn btn-sm btn-danger">Hapus</button>
            </td>
          </tr>
        </tbody>
      </table>

      <div class="text-end" v-if="draftItems.length > 0">
        <button @click="submitOrder" class="btn btn-success px-5">Simpan & Kirim Order</button>
      </div>
    </div>
  </div>
</template>