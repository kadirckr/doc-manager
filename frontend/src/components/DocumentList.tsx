import type { EnumOption, EnumsResponse, SearchResponse } from '../api'

interface Props {
  enums: EnumsResponse | null
  result: SearchResponse | null
  loading: boolean
  error: string | null
  onPageChange: (page: number) => void
}

function labelOf(options: EnumOption[] | undefined, value: number | null): string {
  if (value == null) return 'Belirtilmemiş'
  return options?.find((o) => o.value === value)?.label ?? String(value)
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('tr-TR')
}

export default function DocumentList({ enums, result, loading, error, onPageChange }: Props) {
  if (loading) return <p className="muted">Yükleniyor…</p>
  if (error) return <p className="error">{error}</p>
  if (!result) return null

  const totalPages = Math.ceil(result.totalCount / result.pageSize)
  const currentPage = result.page

  return (
    <div>
      <div className="result-bar">
        <span className="count">{result.totalCount} doküman bulundu</span>
      </div>

      {result.items.length === 0 ? (
        <div className="empty">
          <p>Eşleşen doküman bulunamadı.</p>
          <p className="muted">Aramayı sadeleştirmeyi ya da filtreleri kaldırmayı deneyin.</p>
        </div>
      ) : (
        <>
          <table className="doc-table">
            <thead>
              <tr>
                <th>Dosya adı</th>
                <th>Tür</th>
                <th>Statü</th>
                <th>Tarih</th>
              </tr>
            </thead>
            <tbody>
              {result.items.map((d) => (
                <tr key={d.id}>
                  <td className="filename">{d.fileName}</td>
                  <td>{labelOf(enums?.types, d.type)}</td>
                  <td>{labelOf(enums?.statuses, d.status)}</td>
                  <td>{formatDate(d.uploadedAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>

          {totalPages > 1 && (
            <div className="pagination">
              <button
                className="btn"
                disabled={currentPage <= 1}
                onClick={() => onPageChange(currentPage - 1)}
              >
                ‹ Önceki
              </button>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map((p) => (
                <button
                  key={p}
                  className={`btn pagination-page${p === currentPage ? ' active' : ''}`}
                  onClick={() => onPageChange(p)}
                >
                  {p}
                </button>
              ))}

              <button
                className="btn"
                disabled={currentPage >= totalPages}
                onClick={() => onPageChange(currentPage + 1)}
              >
                Sonraki ›
              </button>
            </div>
          )}
        </>
      )}
    </div>
  )
}
