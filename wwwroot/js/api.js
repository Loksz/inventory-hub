/**
 * InventoryHub - Capa de comunicación con la API
 * Activity 1: Generada con Microsoft Copilot
 * Activity 3: Estructura JSON estandarizada para todas las solicitudes
 */

const API_BASE = '/api';

// Activity 4: Caché en memoria para optimizar solicitudes repetidas
const cache = new Map();
const CACHE_TTL = 30000; // 30 segundos

function getCached(key) {
    const entry = cache.get(key);
    if (!entry) return null;
    if (Date.now() - entry.timestamp > CACHE_TTL) {
        cache.delete(key);
        return null;
    }
    return entry.data;
}

function setCache(key, data) {
    cache.set(key, { data, timestamp: Date.now() });
}

function clearCache() {
    cache.clear();
}

// Manejador central de solicitudes HTTP con estructura JSON estandarizada
async function request(method, endpoint, body = null, useCache = false) {
    const cacheKey = `${method}:${endpoint}`;

    if (useCache && method === 'GET') {
        const cached = getCached(cacheKey);
        if (cached) return cached;
    }

    const options = {
        method,
        headers: { 'Content-Type': 'application/json' },
    };

    if (body) options.body = JSON.stringify(body);

    // Activity 2: Manejo de errores de integración (red, servidor, validación)
    try {
        const response = await fetch(`${API_BASE}${endpoint}`, options);
        const json = await response.json();

        if (!response.ok) {
            throw new Error(json.message || json.title || `Error ${response.status}`);
        }

        if (useCache && method === 'GET') {
            setCache(cacheKey, json);
        }

        return json;
    } catch (error) {
        if (error instanceof TypeError) {
            throw new Error('No se pudo conectar con el servidor. Verifica tu conexión.');
        }
        throw error;
    }
}

// API de Productos
const ProductsApi = {
    getAll: (search = '', categoryId = '') => {
        const params = new URLSearchParams();
        if (search)     params.append('search', search);
        if (categoryId) params.append('categoryId', categoryId);
        const query = params.toString() ? `?${params}` : '';
        return request('GET', `/products${query}`, null, true);
    },
    getLowStock: () => request('GET', '/products/low-stock', null, true),
    getById:     (id)       => request('GET', `/products/${id}`),
    create:      (data)     => { clearCache(); return request('POST', '/products', data); },
    update:      (id, data) => { clearCache(); return request('PUT',  `/products/${id}`, data); },
    delete:      (id)       => { clearCache(); return request('DELETE', `/products/${id}`); },
};

// API de Categorías
const CategoriesApi = {
    getAll: () => request('GET', '/categories', null, true),
};
