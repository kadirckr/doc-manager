// Thin API client over fetch. The SPA uses relative "/api" URLs (proxied to the backend).

const BASE = '/api/v1'

export interface EnumOption {
  value: number
  label: string
}

export interface EnumsResponse {
  types: EnumOption[]
  statuses: EnumOption[]
}

export interface DocumentItem {
  id: string
  fileName: string
  uploadedAt: string
  type: number | null
  status: number | null
}

export interface SearchResponse {
  items: DocumentItem[]
  totalCount: number
  page: number
  pageSize: number
}

export interface UploadResponse {
  id: string
  fileName: string
  wasRenamed: boolean
}

export interface SearchParams {
  q?: string
  type?: number
  status?: number
  page?: number
  pageSize?: number
}

export async function getEnums(): Promise<EnumsResponse> {
  const res = await fetch(`${BASE}/enums`)
  if (!res.ok) throw new Error('Seçenekler yüklenemedi.')
  return res.json()
}

export async function searchDocuments(params: SearchParams): Promise<SearchResponse> {
  const qs = new URLSearchParams()
  if (params.q) qs.set('q', params.q)
  if (params.type != null) qs.set('type', String(params.type))
  if (params.status != null) qs.set('status', String(params.status))
  if (params.page) qs.set('page', String(params.page))
  if (params.pageSize) qs.set('pageSize', String(params.pageSize))

  const res = await fetch(`${BASE}/documents?${qs.toString()}`)
  if (!res.ok) throw new Error('Arama başarısız oldu.')
  return res.json()
}

export async function checkDocumentExists(fileName: string): Promise<boolean> {
  const qs = new URLSearchParams({ fileName })
  const res = await fetch(`${BASE}/documents/exists?${qs.toString()}`)
  if (!res.ok) throw new Error('Kontrol başarısız oldu.')
  const data: { exists: boolean } = await res.json()
  return data.exists
}

export async function uploadDocument(file: File, type: number, status: number): Promise<UploadResponse> {
  const form = new FormData()
  form.append('file', file)
  form.append('type', String(type))
  form.append('status', String(status))

  const res = await fetch(`${BASE}/documents`, { method: 'POST', body: form })
  if (!res.ok) throw new Error('Yükleme başarısız oldu.')
  return res.json()
}
