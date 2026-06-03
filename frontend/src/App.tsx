import { useCallback, useEffect, useState } from 'react'
import { getEnums, searchDocuments, type EnumsResponse, type SearchParams, type SearchResponse } from './api'
import SearchBar from './components/SearchBar'
import DocumentList from './components/DocumentList'
import UploadForm from './components/UploadForm'

export default function App() {
  const [enums, setEnums] = useState<EnumsResponse | null>(null)
  const [applied, setApplied] = useState<SearchParams>({})
  const [result, setResult] = useState<SearchResponse | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const runSearch = useCallback(async (params: SearchParams) => {
    setLoading(true)
    setError(null)
    setApplied(params)
    try {
      setResult(await searchDocuments(params))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Bir hata oluştu.')
      setResult(null)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    getEnums().then(setEnums).catch(() => setEnums(null))
    runSearch({})
  }, [runSearch])

  return (
    <div className="app">
      <header className="app-header">
        <h1>Doküman Yönetimi</h1>
      </header>

      <UploadForm enums={enums} onUploaded={() => runSearch(applied)} />

      <section className="panel">
        <SearchBar enums={enums} onSearch={(p) => runSearch({ ...p, page: 1 })} />
        <DocumentList
          enums={enums}
          result={result}
          loading={loading}
          error={error}
          onPageChange={(page) => runSearch({ ...applied, page })}
        />
      </section>
    </div>
  )
}
