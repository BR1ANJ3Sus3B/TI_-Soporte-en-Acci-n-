import { useEffect, useRef, useState } from 'react';
import { Camera, CameraOff } from 'lucide-react';

export function CameraTool() {
  const video = useRef<HTMLVideoElement>(null);
  const stream = useRef<MediaStream | null>(null);
  const mounted = useRef(true);
  const [active, setActive] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

  function stop() {
    stream.current?.getTracks().forEach((track) => track.stop());
    stream.current = null;
    if (video.current) video.current.srcObject = null;
    setActive(false);
  }

  useEffect(() => { mounted.current = true; return () => { mounted.current = false; stream.current?.getTracks().forEach((track) => track.stop()); }; }, []);

  async function start() {
    setError('');
    if (!navigator.mediaDevices?.getUserMedia) {
      setError('La cámara necesita un navegador compatible y una conexión segura (HTTPS).');
      return;
    }
    setBusy(true);
    try {
      const selected = await navigator.mediaDevices.getUserMedia({ video: { facingMode: 'environment' }, audio: false });
      if (!mounted.current) { selected.getTracks().forEach((track) => track.stop()); return; }
      stream.current = selected;
      if (video.current) video.current.srcObject = selected;
      setActive(true);
    } catch {
      if (mounted.current) setError('No se pudo abrir la cámara. Revisa el permiso y vuelve a intentarlo.');
    } finally { if (mounted.current) setBusy(false); }
  }

  return <section className="card camera-tool"><Camera size={27} aria-hidden="true" /><h2>Inspección visual</h2><p>Usa la cámara para observar una etiqueta, cable o equipo durante una revisión. La imagen solo se muestra en este dispositivo.</p><video ref={video} autoPlay playsInline muted aria-label="Vista de la cámara" hidden={!active} />{error && <p role="alert">{error}</p>}{active ? <button className="button ghost" onClick={stop}><CameraOff size={17} /> Apagar cámara</button> : <button className="button" disabled={busy} onClick={() => void start()}><Camera size={17} /> {busy ? 'Abriendo cámara…' : 'Activar cámara'}</button>}</section>;
}
