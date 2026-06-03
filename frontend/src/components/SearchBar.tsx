import { useRef, useState, type FormEvent, type KeyboardEvent } from 'react'
import type { EnumsResponse, SearchParams } from '../api'

interface Props {
  enums: EnumsResponse | null
  onSearch: (params: SearchParams) => void
}

export default function SearchBar({ enums, onSearch }: Props) {
  const [tags, setTags] = useState<string[]>([])
  const [input, setInput] = useState('')
  const [type, setType] = useState('')
  const [status, setStatus] = useState('')
  const inputRef = useRef<HTMLInputElement>(null)

  const addTag = (value: string) => {
    const trimmed = value.trim()
    if (trimmed && !tags.includes(trimmed))
      setTags(prev => [...prev, trimmed])
    setInput('')
  }

  const removeTag = (tag: string) =>
    setTags(prev => prev.filter(t => t !== tag))

  const handleKeyDown = (e: KeyboardEvent<HTMLInputElement>) => {
    if ((e.key === 'Enter' || e.key === ' ') && input.trim()) {
      e.preventDefault()
      addTag(input)
      return
    }
    if (e.key === 'Backspace' && input === '' && tags.length > 0)
      setTags(prev => prev.slice(0, -1))
  }

  const submit = (e: FormEvent) => {
    e.preventDefault()
    const allTags = input.trim() ? [...tags, input.trim()] : tags
    setTags(allTags)
    setInput('')
    onSearch({
      q: allTags.length ? allTags.join(' ') : undefined,
      type: type ? Number(type) : undefined,
      status: status ? Number(status) : undefined,
    })
  }

  const clear = () => {
    setTags([])
    setInput('')
    setType('')
    setStatus('')
    onSearch({})
  }

  return (
    <form className="searchbar" onSubmit={submit}>
      <div
        className="tag-input search-input"
        onClick={() => inputRef.current?.focus()}
      >
        {tags.map(tag => (
          <span key={tag} className="search-tag">
            {tag}
            <button
              type="button"
              className="search-tag-remove"
              onClick={(e) => { e.stopPropagation(); removeTag(tag) }}
              tabIndex={-1}
            >
              ✕
            </button>
          </span>
        ))}
        <input
          ref={inputRef}
          type="text"
          placeholder={tags.length === 0 ? 'Doküman ara…' : ''}
          value={input}
          onChange={e => setInput(e.target.value)}
          onKeyDown={handleKeyDown}
        />
      </div>
      <select value={type} onChange={(e) => setType(e.target.value)}>
        <option value="">Tüm türler</option>
        {enums?.types.map((t) => (
          <option key={t.value} value={t.value}>{t.label}</option>
        ))}
      </select>
      <select value={status} onChange={(e) => setStatus(e.target.value)}>
        <option value="">Tüm statüler</option>
        {enums?.statuses.map((s) => (
          <option key={s.value} value={s.value}>{s.label}</option>
        ))}
      </select>
      <button type="submit" className="btn btn-primary">Ara</button>
      <button type="button" className="btn" onClick={clear}>Temizle</button>
    </form>
  )
}
