import { useState, type FormEvent } from 'react';
import { Search, ShieldCheck, ExternalLink } from 'lucide-react';

type Advisory = { id: string; summary?: string; modified?: string; withdrawn?: string };
type ResponseData = { vulns?: Advisory[]; next_page_token?: string };

export function SecurityLookup() {
  const [name, setName] = useState('');
  const [result, setResult] = useState<ResponseData | null>(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const packageName = name.trim();
    if (!packageName) { setError('Escribe el nombre de un paquete.'); return; }
    setError(''); setResult(null); setLoading(true);
    try {
      const response = await fetch('https://api.osv.dev/v1/query', {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ package: { name: packageName, ecosystem: 'npm' } }),
        signal: AbortSignal.timeout(15000),
      });
      if (!response.ok) throw new Error('OSV.dev no pudo procesar la consulta. Verifica los datos e inténtalo de nuevo.');
      const data = await response.json() as ResponseData;
      if (data.vulns && !Array.isArray(data.vulns)) throw new Error('OSV.dev devolvió una respuesta inesperada.');
      setResult({ vulns: (data.vulns ?? []).filter(item => typeof item.id === 'string' && /^[A-Za-z0-9._-]{1,128}$/.test(item.id) && !item.withdrawn), next_page_token: data.next_page_token });
    } catch (failure) {
      setError(failure instanceof TypeError || (failure instanceof DOMException && failure.name === 'TimeoutError') ? 'No se pudo conectar con OSV.dev. Revisa tu conexión.' : failure instanceof Error ? failure.message : 'No se pudo completar la consulta.');
    } finally { setLoading(false); }
  }
  return <div className="page"><div className="page-title"><p className="eyebrow">SEGURIDAD</p><h1>Revisar un paquete</h1><p>Busca avisos de seguridad de una biblioteca de JavaScript.</p></div>
    <section className="security-intro"><ShieldCheck size={28} /><div><h2>¿Cómo funciona?</h2><p>Escribe el nombre de una biblioteca de npm. Consultaremos los avisos conocidos en OSV.dev.</p></div></section>
    <form className="security-form card security-simple-form" onSubmit={(event) => void submit(event)}><label>Nombre del paquete<input required maxLength={214} value={name} onChange={(event) => setName(event.target.value)} placeholder="Por ejemplo: lodash" /></label><button className="button" type="submit" disabled={loading}><Search size={17} />{loading ? 'Buscando…' : 'Revisar'}</button></form>
    {error && <p className="notice" role="alert">{error}</p>}
    {result && <section className="security-results" aria-live="polite"><h2>{result.vulns?.length ? 'Se encontraron avisos' : 'No encontramos avisos'}</h2><p>{result.vulns?.length ? 'Estos avisos pueden afectar a diferentes versiones del paquete. Consulta la fuente para conocer los detalles.' : 'No hay avisos en esta respuesta. Esto no garantiza que el paquete sea seguro.'}</p>{result.next_page_token && <p className="notice">Puede haber más avisos disponibles en la fuente.</p>}<div className="security-simple-list">{result.vulns?.slice(0, 3).map((item, index) => <article className="card security-simple-item" key={item.id}><div><h3>Aviso de seguridad {index + 1}</h3><p>Referencia: {item.id}</p></div><a href={`https://osv.dev/vulnerability/${encodeURIComponent(item.id)}`} target="_blank" rel="noreferrer">Ver detalles <ExternalLink size={15} /></a></article>)}</div>{(result.vulns?.length ?? 0) > 3 && <p>Mostramos 3 avisos de esta respuesta.</p>}<p className="muted">Información proporcionada por <a href="https://osv.dev/" target="_blank" rel="noreferrer">OSV.dev</a>; los detalles pueden estar en inglés.</p></section>}
  </div>;
}
