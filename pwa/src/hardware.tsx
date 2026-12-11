import { useEffect, useState } from 'react';
import { Cpu, ShieldCheck } from 'lucide-react';
import { useAuth } from './auth';
import { api } from './lib';

type InventoryRow = { id: string; computerName: string; platform: string; scannedAt: string };

export function HardwareInventory() {
  const { token, user } = useAuth();
  const [rows, setRows] = useState<InventoryRow[]>([]);
  const [status, setStatus] = useState('');
  const browser = {
    platform: navigator.platform,
    cores: navigator.hardwareConcurrency ?? 'No disponible',
    memory: (navigator as Navigator & { deviceMemory?: number }).deviceMemory ?? 'No disponible',
  };

  useEffect(() => {
    if (!token) return;
    void api<InventoryRow[]>('/api/v1/computadoras', token)
      .then(setRows)
      .catch(() => setStatus('No se pudo consultar el historial autorizado.'));
  }, [token]);

  return <div className="page"><div className="page-title"><p className="eyebrow">TI: SOPORTE EN ACCIÓN</p><h1>Inventario de hardware</h1><p>Información disponible desde este navegador e inventarios autorizados.</p></div>
    <section className="card"><Cpu/><h2>Información del navegador</h2><dl><dt>Plataforma</dt><dd>{browser.platform}</dd><dt>Núcleos lógicos</dt><dd>{browser.cores}</dd><dt>Memoria estimada</dt><dd>{browser.memory === 'No disponible' ? 'No disponible' : `${browser.memory} GB`}</dd></dl><p className="muted">Por seguridad, la PWA no puede ejecutar WMI ni PowerShell. Usa Flutter para Windows para detectar CPU, RAM, discos y GPU reales.</p></section>
    {user ? <section className="section"><div className="section-head"><h2>Historial de análisis</h2></div>{status ? <p className="muted">{status}</p> : rows.length ? <div className="grid">{rows.map((row) => <article className="card" key={row.id}><h3>{row.computerName}</h3><p>{row.platform}</p><small>{new Date(row.scannedAt).toLocaleString()}</small></article>)}</div> : <p className="muted">Aún no hay análisis guardados.</p>}</section> : <section className="card empty"><ShieldCheck/><h2>Inicia sesión para ver el historial</h2><p>Los inventarios pertenecen a la cuenta que autorizó su registro.</p></section>}
  </div>;
}
