import { useAuth } from './AuthContext';
import { AlertMessage, Card, StatusBadge } from '../components/ui';

export function AuthProfilePage() {
  const { user } = useAuth();
  return <Card><h1>Perfil de sesión</h1><StatusBadge label={user ? 'Sesión activa' : 'Acceso requerido'} tone="info" />
    {user && <><h2>{user.name}</h2><p>{user.email}</p></>}
    <AlertMessage title="Perfil completo" tone="info">Consulta /perfil para ver las estadísticas verificadas de la API.</AlertMessage>
  </Card>;
}
