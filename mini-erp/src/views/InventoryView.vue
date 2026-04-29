<script setup>
import { ref, computed, onMounted } from 'vue'

const API_URL = 'https://localhost:7183/api' // Sesuaikan dengan port .NET kamu
const products = ref([])

// Search & Pagination
const searchQuery = ref('')
const currentPage = ref(1)
const itemsPerPage = 10

// Filter data berdasarkan pencarian (Kode atau Nama)
const filteredProducts = computed(() => {
  if (!searchQuery.value) return products.value
  const searchLower = searchQuery.value.toLowerCase()
  return products.value.filter(p => 
    p.name.toLowerCase().includes(searchLower) || 
    p.code.toLowerCase().includes(searchLower)
  )
})

// Hitung total halaman berdasarkan data yang sudah difilter
const totalPages = computed(() => {
  return Math.ceil(filteredProducts.value.length / itemsPerPage)
})

// Ambil potongan data untuk halaman saat ini
const paginatedProducts = computed(() => {
  const start = (currentPage.value - 1) * itemsPerPage
  const end = start + itemsPerPage
  return filteredProducts.value.slice(start, end)
})

// Fungsi untuk pindah halaman
const changePage = (page) => {
  if (page >= 1 && page <= totalPages.value) {
    currentPage.value = page
  }
}

// State untuk form Adjustment
const adj = ref({
  productId: '',
  type: 'In',
  qty: 1,
  reason: ''
})

const fetchProducts = async () => {
  const res = await fetch(`${API_URL}/products`)
  products.value = await res.json()
  currentPage.value = 1
  searchQuery.value = ''
}

// Fungsi eksekusi Adjustment
const submitAdjustment = async () => {
  if (!adj.value.productId || adj.value.qty < 1 || !adj.value.reason) {
    alert("Harap isi produk, qty, dan alasan yang jelas!");
    return;
  }

  const res = await fetch(`${API_URL}/products/adjust`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(adj.value)
  })

  if (res.ok) {
    alert("Adjustment Berhasil!");
    // Reset Form
    adj.value.productId = '';
    adj.value.qty = 1;
    adj.value.reason = '';
    // Refresh Data
    fetchProducts();
  } else {
    alert("Gagal: " + await res.text());
  }
}
const newProduct = ref({ code: '', name: '', price: 0, stockQty: 0 })

const addProduct = async () => {
  if (!newProduct.value.code || !newProduct.value.name) return alert("Isi nama dan kode!");

  const res = await fetch(`${API_URL}/products`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(newProduct.value)
  })

  if (res.ok) {
    alert("Barang Berhasil Ditambah!");
    newProduct.value = { code: '', name: '', price: 0, stockQty: 0 };
    fetchProducts(); // Refresh tabel
  }
}

// State untuk Edit
const editProduct = ref(null) // Menyimpan objek produk yang sedang dipilih untuk diedit

const openEditModal = (product) => {
  // Gunakan spread operator (...) agar tidak mengubah data asli di tabel sebelum di-save
  editProduct.value = { ...product }
}

const updateProduct = async () => {
  const res = await fetch(`${API_URL}/products/${editProduct.value.id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(editProduct.value)
  })

  if (res.ok) {
    alert("Perubahan Berhasil Disimpan!")
    editProduct.value = null // Tutup modal (logika sederhana)
    fetchProducts()
  } else {
    alert("Gagal memperbarui data")
  }
}
onMounted(fetchProducts)
</script>

<template>
    <div>
        <div class="card shadow-sm mb-4 border-primary">
    <div class="card-header bg-primary text-white fw-bold">Tambah Master Barang Baru</div>
    <div class="card-body">
        <div class="row g-2">
        <div class="col-md-2"><input v-model="newProduct.code" type="text" class="form-control" placeholder="Kode (A001)"></div>
        <div class="col-md-4"><input v-model="newProduct.name" type="text" class="form-control" placeholder="Nama Barang"></div>
        <div class="col-md-2"><input v-model="newProduct.price" type="number" class="form-control" placeholder="Harga"></div>
        <div class="col-md-2"><input v-model="newProduct.stockQty" type="number" class="form-control" placeholder="Stok Awal"></div>
        <div class="col-md-2"><button @click="addProduct" class="btn btn-primary w-100">Simpan Barang</button></div>
        </div>
    </div>
    </div>
    <div class="card shadow-sm mb-4 border-info">
      <div class="card-header bg-info text-white fw-bold">
        <i class="bi bi-tools"></i> Adjustment Stok (In / Out)
      </div>
      <div class="card-body">
        <div class="row g-2 align-items-center">
          <div class="col-md-3">
            <select v-model="adj.productId" class="form-select">
              <option value="">-- Pilih Barang --</option>
              <option v-for="p in products" :key="p.id" :value="p.id">
                {{ p.name }} (Stok: {{ p.stockQty }})
              </option>
            </select>
          </div>
          <div class="col-md-2">
            <select v-model="adj.type" class="form-select">
              <option value="In">Masuk (In)</option>
              <option value="Out">Keluar (Out)</option>
            </select>
          </div>
          <div class="col-md-2">
            <input v-model="adj.qty" type="number" class="form-control" placeholder="Qty" min="1">
          </div>
          <div class="col-md-3">
            <input v-model="adj.reason" type="text" class="form-control" placeholder="Alasan (Msl: Barang Rusak)">
          </div>
          <div class="col-md-2">
            <button @click="submitAdjustment" class="btn btn-info w-100 text-white fw-bold">Proses</button>
          </div>
        </div>
      </div>
    </div>

    <div class="card shadow-sm">
      <div class="card-header bg-dark text-white p-3">
        <div class="row align-items-center">
          <div class="col-md-4">
            <h5 class="mb-0">Monitoring Stok Barang</h5>
          </div>
          <div class="col-md-5">
            <input v-model="searchQuery" @input="currentPage = 1" type="text" class="form-control form-control-sm" placeholder="Cari kode atau nama barang...">
          </div>
          <div class="col-md-3 text-end">
            <button @click="fetchProducts" class="btn btn-sm btn-outline-light">Refresh Data</button>
          </div>
        </div>
      </div>
      
      <div class="card-body p-0">
        <table class="table table-hover align-middle mb-0">
          <thead class="table-light">
            <tr>
              <th class="ps-3">Kode Produk</th>
              <th>Nama Barang</th>
              <th class="text-end">Harga Satuan</th>
              <th class="text-center">Stok Tersedia</th>
              <th class="text-center">Aksi</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="p in paginatedProducts" :key="p.id">
              <td class="ps-3"><code>{{ p.code }}</code></td>
              <td>{{ p.name }}</td>
              <td class="text-end">Rp {{ p.price.toLocaleString() }}</td>
              <td class="text-center">
                <span class="badge rounded-pill" :class="p.stockQty < 5 ? 'bg-danger' : 'bg-success'">
                  {{ p.stockQty }} unit
                </span>
              </td>
              <td class="text-center">
                <button @click="openEditModal(p)" class="btn btn-sm btn-warning" data-bs-toggle="modal" data-bs-target="#editModal">Edit</button>
              </td>
            </tr>
            <tr v-if="paginatedProducts.length === 0">
              <td colspan="5" class="text-center py-4 text-muted">
                Barang tidak ditemukan.
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="card-footer bg-white d-flex justify-content-between align-items-center py-2" v-if="totalPages > 1">
        <span class="text-muted small">
          Menampilkan halaman {{ currentPage }} dari {{ totalPages }}
        </span>
        <ul class="pagination pagination-sm mb-0">
          <li class="page-item" :class="{ disabled: currentPage === 1 }">
            <button class="page-link" @click="changePage(currentPage - 1)">Sebelumnya</button>
          </li>
          <li class="page-item" v-for="page in totalPages" :key="page" :class="{ active: currentPage === page }">
            <button class="page-link" @click="changePage(page)">{{ page }}</button>
          </li>
          <li class="page-item" :class="{ disabled: currentPage === totalPages }">
            <button class="page-link" @click="changePage(currentPage + 1)">Selanjutnya</button>
          </li>
        </ul>
      </div>
    </div>

     <!-- Edit Modal -->
     <div class="modal fade" id="editModal" tabindex="-1" aria-hidden="true">
       <div class="modal-dialog">
         <div class="modal-content" v-if="editProduct">
           <div class="modal-header bg-warning">
             <h5 class="modal-title">Edit Detail Barang: {{ editProduct.name }}</h5>
             <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
           </div>
           <div class="modal-body">
             <div class="mb-3">
               <label class="form-label">Kode Barang</label>
               <input v-model="editProduct.code" type="text" class="form-control">
             </div>
             <div class="mb-3">
               <label class="form-label">Nama Barang</label>
               <input v-model="editProduct.name" type="text" class="form-control">
             </div>
             <div class="mb-3">
               <label class="form-label">Harga Satuan (Rp)</label>
               <input v-model="editProduct.price" type="number" class="form-control">
             </div>
             <div class="alert alert-info small">
               Catatan: Stok tidak bisa diubah di sini. Gunakan panel <strong>Adjustment</strong> untuk mengubah stok.
             </div>
           </div>
           <div class="modal-footer">
             <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Batal</button>
             <button @click="updateProduct" type="button" class="btn btn-primary" data-bs-dismiss="modal">Simpan Perubahan</button>
           </div>
         </div>
       </div>
     </div>
   </div>
</template>