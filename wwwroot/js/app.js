/**
 * InventoryHub - Lógica principal de la aplicación
 * Activity 4: Optimizado con debounce y renderizado eficiente
 */

// Estado de la aplicación
const state = {
    products: [],
    categories: [],
    editingId: null,
    searchTimeout: null,
};

// ─── Inicialización ───────────────────────────────────────────────────────────

document.addEventListener('DOMContentLoaded', async () => {
    await loadCategories();
    await loadProducts();
    setupEventListeners();
});

// ─── Carga de datos ───────────────────────────────────────────────────────────

async function loadCategories() {
    try {
        const res = await CategoriesApi.getAll();
        state.categories = res.data;
        populateCategorySelects();
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function loadProducts(search = '', categoryId = '') {
    try {
        const res = await ProductsApi.getAll(search, categoryId);
        state.products = res.data;
        renderProducts();
        updateStats();
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function loadLowStock() {
    try {
        const res = await ProductsApi.getLowStock();
        state.products = res.data;
        renderProducts();
    } catch (err) {
        showToast(err.message, 'error');
    }
}

// ─── Renderizado ──────────────────────────────────────────────────────────────

function renderProducts() {
    const tbody = document.getElementById('productsTableBody');
    const empty = document.getElementById('emptyState');

    if (!state.products.length) {
        tbody.innerHTML = '';
        empty.classList.remove('hidden');
        return;
    }

    empty.classList.add('hidden');
    tbody.innerHTML = state.products.map(p => {
        const cat = state.categories.find(c => c.id === p.categoryId);
        const isLow = p.stock < p.minStock;
        return `
        <tr>
            <td><span class="sku-badge">${p.sku}</span></td>
            <td><strong>${p.name}</strong><br><small class="text-muted">${p.description}</small></td>
            <td>${cat ? cat.name : '—'}</td>
            <td>$${p.price.toFixed(2)}</td>
            <td>
                <span class="stock-badge ${isLow ? 'stock-badge--low' : 'stock-badge--ok'}">
                    ${p.stock} ${isLow ? '⚠️' : '✓'}
                </span>
            </td>
            <td class="actions">
                <button class="btn btn-sm btn-edit" onclick="openEditModal(${p.id})">Editar</button>
                <button class="btn btn-sm btn-delete" onclick="deleteProduct(${p.id})">Eliminar</button>
            </td>
        </tr>`;
    }).join('');
}

function populateCategorySelects() {
    const options = state.categories.map(c => `<option value="${c.id}">${c.name}</option>`).join('');
    document.getElementById('filterCategory').innerHTML = '<option value="">Todas</option>' + options;
    document.getElementById('formCategory').innerHTML   = '<option value="">Selecciona...</option>' + options;
}

function updateStats() {
    const lowStockCount = state.products.filter(p => p.stock < p.minStock).length;
    document.getElementById('statTotal').textContent    = state.products.length;
    document.getElementById('statLowStock').textContent = lowStockCount;
    document.getElementById('statValue').textContent    =
        '$' + state.products.reduce((s, p) => s + p.price * p.stock, 0).toFixed(2);
}

// ─── Formulario (Crear / Editar) ──────────────────────────────────────────────

function openCreateModal() {
    state.editingId = null;
    document.getElementById('modalTitle').textContent = 'Nuevo Producto';
    document.getElementById('productForm').reset();
    document.getElementById('formActive').closest('.form-group').classList.add('hidden');
    document.getElementById('modal').classList.remove('hidden');
}

async function openEditModal(id) {
    try {
        const res = await ProductsApi.getById(id);
        const p = res.data;
        state.editingId = id;
        document.getElementById('modalTitle').textContent = 'Editar Producto';
        document.getElementById('formName').value        = p.name;
        document.getElementById('formDescription').value = p.description;
        document.getElementById('formCategory').value    = p.categoryId;
        document.getElementById('formPrice').value       = p.price;
        document.getElementById('formStock').value       = p.stock;
        document.getElementById('formMinStock').value    = p.minStock;
        document.getElementById('formSku').value         = p.sku;
        document.getElementById('formActive').checked    = p.isActive;
        document.getElementById('formActive').closest('.form-group').classList.remove('hidden');
        document.getElementById('modal').classList.remove('hidden');
    } catch (err) {
        showToast(err.message, 'error');
    }
}

function closeModal() {
    document.getElementById('modal').classList.add('hidden');
}

async function handleFormSubmit(e) {
    e.preventDefault();
    const data = {
        name:        document.getElementById('formName').value,
        description: document.getElementById('formDescription').value,
        categoryId:  parseInt(document.getElementById('formCategory').value),
        price:       parseFloat(document.getElementById('formPrice').value),
        stock:       parseInt(document.getElementById('formStock').value),
        minStock:    parseInt(document.getElementById('formMinStock').value),
        sku:         document.getElementById('formSku').value,
        isActive:    document.getElementById('formActive').checked,
    };

    try {
        if (state.editingId) {
            await ProductsApi.update(state.editingId, data);
            showToast('Producto actualizado correctamente.', 'success');
        } else {
            await ProductsApi.create(data);
            showToast('Producto creado correctamente.', 'success');
        }
        closeModal();
        await loadProducts(
            document.getElementById('searchInput').value,
            document.getElementById('filterCategory').value
        );
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function deleteProduct(id) {
    if (!confirm('¿Estás seguro de que deseas eliminar este producto?')) return;
    try {
        await ProductsApi.delete(id);
        showToast('Producto eliminado.', 'success');
        await loadProducts();
    } catch (err) {
        showToast(err.message, 'error');
    }
}

// ─── Búsqueda con debounce (Activity 4) ──────────────────────────────────────

function setupEventListeners() {
    document.getElementById('searchInput').addEventListener('input', e => {
        clearTimeout(state.searchTimeout);
        state.searchTimeout = setTimeout(() => {
            loadProducts(e.target.value, document.getElementById('filterCategory').value);
        }, 350); // debounce de 350ms
    });

    document.getElementById('filterCategory').addEventListener('change', e => {
        loadProducts(document.getElementById('searchInput').value, e.target.value);
    });

    document.getElementById('btnLowStock').addEventListener('click', loadLowStock);
    document.getElementById('btnAll').addEventListener('click', () => loadProducts());
    document.getElementById('btnNew').addEventListener('click', openCreateModal);
    document.getElementById('productForm').addEventListener('submit', handleFormSubmit);
    document.getElementById('btnCloseModal').addEventListener('click', closeModal);
}

// ─── Toast de notificaciones ──────────────────────────────────────────────────

function showToast(message, type = 'success') {
    const toast = document.getElementById('toast');
    toast.textContent = message;
    toast.className = `toast toast--${type} toast--visible`;
    setTimeout(() => toast.classList.remove('toast--visible'), 3500);
}
