const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5001';
const AUTH_HEADER = 'Basic ' + btoa('admin:admin');

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      'Authorization': AUTH_HEADER,
      ...(options?.headers as Record<string, string>),
    },
  });
  if (res.status === 204 || res.headers.get('content-length') === '0') {
    return undefined as T;
  }
  const text = await res.text();
  if (!res.ok) {
    let msg = `Request failed (${res.status})`;
    try {
      const data = JSON.parse(text);
      if (data.error) msg = data.error;
      else if (data.message) msg = data.message;
    } catch { /* ignore */ }
    throw new Error(msg);
  }
  return text ? JSON.parse(text) : (undefined as T);
}

// --- Types ---

export interface BillItem {
  Id: string;
  ProductId: string;
  Quantity: number;
  Price: number;
  DiscountPercent: number;
}

export interface Bill {
  Id: string;
  BuyerId: string;
  Buyer: string;
  PaymentStatus: string;
  ShipmentStatus: string;
  CreatedAt: string;
  Items: BillItem[];
}

export interface BillStatus {
  Id: string;
  BuyerId: string;
  Buyer: string;
  PaymentStatus: string;
  ShipmentStatus: string;
}

export interface BuyerListItem {
  Id: string;
  Name: string;
}

export interface Buyer {
  Id: string;
  Name: string;
  Phone: string | null;
  Email: string | null;
  Address: string | null;
}

export interface Product {
  Id: string;
  Name: string;
  Vat: string;
}

// --- Bills ---

export async function fetchBills(): Promise<Bill[]> {
  return request<Bill[]>('/demo/hs/bills');
}

export async function fetchBill(id: string): Promise<BillStatus> {
  return request<BillStatus>(`/demo/hs/bills/${encodeURIComponent(id)}`);
}

export async function updateBillStatus(
  billId: string,
  paymentStatus: string,
  shipmentStatus: string
): Promise<void> {
  await request('/demo/hs/bills/status', {
    method: 'PUT',
    body: JSON.stringify({ BillId: billId, PaymentStatus: paymentStatus, ShipmentStatus: shipmentStatus }),
  });
}

export async function deleteBill(id: string): Promise<void> {
  await request(`/demo/hs/bills/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  });
}

// --- Buyers ---

export async function fetchBuyers(): Promise<BuyerListItem[]> {
  return request<BuyerListItem[]>('/demo/hs/buyers/all');
}

export async function fetchBuyer(id: string): Promise<Buyer> {
  return request<Buyer>(`/demo/hs/buyers/${encodeURIComponent(id)}`);
}

export async function createBuyer(data: {
  Name: string;
  Phone?: string | null;
  Email?: string | null;
  Address?: string | null;
}): Promise<Buyer> {
  return request<Buyer>('/demo/hs/buyers', {
    method: 'POST',
    body: JSON.stringify(data),
  });
}

export async function updateBuyer(id: string, data: {
  Name?: string | null;
  Phone?: string | null;
  Email?: string | null;
  Address?: string | null;
}): Promise<Buyer> {
  return request<Buyer>(`/demo/hs/buyers/${encodeURIComponent(id)}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  });
}

export async function deleteBuyer(id: string): Promise<void> {
  await request(`/demo/hs/buyers/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  });
}

// --- Products ---

export async function fetchProducts(): Promise<Product[]> {
  return request<Product[]>('/demo/hs/products/all');
}

export async function fetchProduct(id: string): Promise<Product> {
  return request<Product>(`/demo/hs/products/${encodeURIComponent(id)}`);
}

export async function createProduct(data: {
  Name: string;
  Vat?: string | null;
}): Promise<Product> {
  return request<Product>('/demo/hs/products', {
    method: 'POST',
    body: JSON.stringify(data),
  });
}

export async function updateProduct(id: string, data: {
  Name?: string | null;
  Vat?: string | null;
}): Promise<Product> {
  return request<Product>(`/demo/hs/products/${encodeURIComponent(id)}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  });
}

export async function deleteProduct(id: string): Promise<void> {
  await request(`/demo/hs/products/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  });
}
