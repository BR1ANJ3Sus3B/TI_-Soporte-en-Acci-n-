import { Palette, Monitor, Puzzle, PlayCircle, Sparkles } from 'lucide-react';
import { useState } from 'react';

const categories = [
  { title: 'Personalización de Alex', description: 'Descubre prendas, accesorios y estilos para darle un toque personal a Alex.', icon: Palette, accent: 'cyan', image: 'outfit', label: 'Ropa y accesorios' },
  { title: 'Objetos decorativos', description: 'Imagina nuevas formas de personalizar tu espacio de trabajo en NovaTech.', icon: Monitor, accent: 'pink', image: 'decor', label: 'Tu espacio de trabajo' },
  { title: 'Contenido adicional', description: 'Explora ideas para misiones secundarias y desafíos especiales de soporte.', icon: Puzzle, accent: 'yellow', image: 'missions', label: 'Nuevos desafíos' },
  { title: 'Anuncios opcionales', description: 'Una opción futura para elegir si quieres ver un anuncio por una recompensa.', icon: PlayCircle, accent: 'blue', image: 'video', label: 'Tú decides' },
];

const products = [
  { name: 'Chaqueta NovaTech', category: 'Personalización de Alex', type: 'Vestimenta', art: 'jacket', description: 'Una chaqueta azul inspirada en el equipo de soporte.' },
  { name: 'Audífonos de soporte', category: 'Personalización de Alex', type: 'Accesorio', art: 'headset', description: 'Un accesorio para completar el estilo de Alex.' },
  { name: 'Planta de escritorio', category: 'Objetos decorativos', type: 'Decoración', art: 'plant', description: 'Añade un toque de naturaleza a tu oficina.' },
  { name: 'Estación de monitores', category: 'Objetos decorativos', type: 'Decoración', art: 'monitors', description: 'Una propuesta para personalizar el espacio de trabajo.' },
  { name: 'Incidente misterioso', category: 'Contenido adicional', type: 'Misión secundaria', art: 'mystery', description: 'Investiga un caso adicional en NovaTech.' },
  { name: 'Desafío de redes', category: 'Contenido adicional', type: 'Desafío', art: 'network', description: 'Pon a prueba tus conocimientos de conectividad.' },
  { name: 'Video de recompensa', category: 'Anuncios opcionales', type: 'Anuncio opcional', art: 'video', description: 'Una propuesta de video que el jugador decide ver.' },
  { name: 'Pista opcional', category: 'Anuncios opcionales', type: 'Ayuda futura', art: 'hint', description: 'Una idea para obtener una pista mediante un anuncio voluntario.' },
];

export function Shop() {
  const [filter, setFilter] = useState('Todas');
  const [selected, setSelected] = useState<string | null>(null);
  const visible = products.filter((product) => filter === 'Todas' || product.category === filter);
  return <div className="page shop-page">
    <div className="shop-heading"><div><p className="eyebrow">NOVATECH · TIENDA</p><h1>Hazlo a tu estilo</h1><p>Explora las ideas que estamos preparando para ampliar tu aventura.</p></div><span className="shop-badge"><Sparkles size={16} /> Vista previa</span></div>
    <section className="shop-hero"><img src="/art/tienda-novatech.png" alt="Ilustración de un técnico junto a accesorios y elementos del juego" /><div className="shop-hero-copy"><span>BIENVENIDO A NOVATECH</span><h2>Más formas de vivir tu aventura</h2><p>Personaliza tu experiencia y descubre nuevos desafíos.</p></div></section>
    <div className="shop-notice" role="note"><strong>Contenido en preparación.</strong> Las categorías son una vista previa: todavía no hay compras, anuncios ni recompensas disponibles.</div>
    <section aria-labelledby="shop-categories"><div className="shop-section-heading"><div><p className="eyebrow">EXPLORA</p><h2 id="shop-categories">La tienda de NovaTech</h2></div><span>4 categorías</span></div><div className="shop-grid">{categories.map(({title, description, icon: Icon, accent, image, label}) => <article className={`shop-card shop-${accent}`} key={title}><div className={`shop-card-art shop-art-${image}`} aria-hidden="true" /><div className="shop-card-body"><div className="shop-card-header"><span className="shop-card-icon"><Icon size={22} /></span><span className="shop-card-tag">{label}</span></div><h3>{title}</h3><p>{description}</p><span className="shop-coming">Próximamente</span></div></article>)}</div></section>
    <section className="shop-catalog" aria-labelledby="shop-products"><div className="shop-section-heading"><div><p className="eyebrow">DESCUBRE</p><h2 id="shop-products">Escaparate de novedades</h2><p>Ejemplos de lo que podría llegar a la tienda.</p></div><span>{visible.length} artículos</span></div>
      <div className="shop-filters" aria-label="Filtrar artículos">{['Todas', ...categories.map((category) => category.title)].map((category) => <button type="button" key={category} className={filter === category ? 'active' : ''} aria-pressed={filter === category} onClick={() => { setFilter(category); setSelected(null); }}>{category}</button>)}</div>
      <div className="product-grid">{visible.map((product) => <article className="product-card" key={product.name}><div className="product-art"><img src={`/art/${product.art}.webp`} alt="" loading="lazy" /><span>VISTA PREVIA</span></div><div className="product-body"><span className="product-type">{product.type}</span><h3>{product.name}</h3><p>{product.description}</p><div className="product-bottom"><span>Próximamente</span><button type="button" aria-expanded={selected === product.name} onClick={() => setSelected(selected === product.name ? null : product.name)}>{selected === product.name ? 'Cerrar' : 'Ver detalles'}</button></div>{selected === product.name && <p className="product-details">Este artículo es una idea en desarrollo. Aún no tiene precio ni está disponible en el juego.</p>}</div></article>)}</div>
    </section>
  </div>;
}
