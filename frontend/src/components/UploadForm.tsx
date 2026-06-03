import { useRef, useState, type FormEvent } from 'react'
import { checkDocumentExists, uploadDocument, type EnumsResponse } from '../api'

interface Props {
  enums: EnumsResponse | null
  onUploaded: () => void
}

type Message = { kind: 'ok' | 'err'; text: string }

export default function UploadForm({ enums, onUploaded }: Props) {
  const [file, setFile] = useState<File | null>(null)
  const [type, setType] = useState('')
  const [status, setStatus] = useState('')
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState<Message | null>(null)
  const [confirm, setConfirm] = useState(false)
  const fileRef = useRef<HTMLInputElement>(null)

  const validate = (): boolean => {
    if (!file) { setMessage({ kind: 'err', text: 'Lütfen bir dosya seçin.' }); return false }
    if (!type) { setMessage({ kind: 'err', text: 'Lütfen tür seçin.' }); return false }
    if (!status) { setMessage({ kind: 'err', text: 'Lütfen statü seçin.' }); return false }
    return true
  }

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setMessage(null)
    if (!validate() || !file) return

    setBusy(true)
    try {
      const exists = await checkDocumentExists(file.name)
      if (exists) {
        setConfirm(true)
        return
      }
    } catch {
      setMessage({ kind: 'err', text: 'Kontrol sırasında bir hata oluştu.' })
      return
    } finally {
      setBusy(false)
    }

    setBusy(true)
    try {
      await doUpload()
    } catch (err) {
      setMessage({ kind: 'err', text: err instanceof Error ? err.message : 'Yükleme başarısız oldu.' })
    } finally {
      setBusy(false)
    }
  }

  const doUpload = async () => {
    if (!file) return
    const res = await uploadDocument(file, Number(type), Number(status))
    setMessage({
      kind: 'ok',
      text: res.wasRenamed
        ? `Yüklendi. Aynı isimde dosya olduğu için "${res.fileName}" olarak kaydedildi.`
        : `"${res.fileName}" başarıyla yüklendi.`,
    })
    setFile(null)
    setType('')
    setStatus('')
    if (fileRef.current) fileRef.current.value = ''
    onUploaded()
  }

  const handleConfirm = async () => {
    setConfirm(false)
    setBusy(true)
    try {
      await doUpload()
    } catch (err) {
      setMessage({ kind: 'err', text: err instanceof Error ? err.message : 'Yükleme başarısız oldu.' })
    } finally {
      setBusy(false)
    }
  }

  const handleCancel = () => setConfirm(false)

  return (
    <section className="panel">
      <h2>Yeni Doküman Yükle</h2>
      <form className="upload-form" onSubmit={submit}>
        <input ref={fileRef} type="file" onChange={(e) => setFile(e.target.files?.[0] ?? null)} />
        <select value={type} onChange={(e) => setType(e.target.value)}>
          <option value="">Tür seçin</option>
          {enums?.types.map((t) => (
            <option key={t.value} value={t.value}>{t.label}</option>
          ))}
        </select>
        <select value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">Statü seçin</option>
          {enums?.statuses.map((s) => (
            <option key={s.value} value={s.value}>{s.label}</option>
          ))}
        </select>
        <button type="submit" className="btn btn-primary" disabled={busy}>
          {busy ? 'Kontrol ediliyor…' : 'Yükle'}
        </button>
      </form>
      {message && <p className={message.kind === 'ok' ? 'success' : 'error'}>{message.text}</p>}

      {confirm && (
        <div className="modal-overlay">
          <div className="modal">
            <p className="modal-title">Aynı isimde dosya mevcut</p>
            <p className="modal-body">
              <strong>"{file?.name}"</strong> adında bir dosya sistemde zaten var.
              Devam ederseniz sisteme duplike kayıt olarak eklenecek.
            </p>
            <div className="modal-actions">
              <button className="btn" onClick={handleCancel}>İptal</button>
              <button className="btn btn-primary" onClick={handleConfirm}>Yine de Yükle</button>
            </div>
          </div>
        </div>
      )}
    </section>
  )
}
