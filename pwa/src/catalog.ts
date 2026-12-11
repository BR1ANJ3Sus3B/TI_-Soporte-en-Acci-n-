import { useEffect, useState } from 'react';
import { useAuth } from './auth';
import { api, apiBase, endpoint } from './lib';
import { localAchievements, localLevels, localMissions, type Achievement, type Level, type Mission } from './domain';

type Resource<T> = { data: T; loading: boolean; error: string | null; source: 'api' | 'local' };
export function useResource<T>(path: string | undefined, fallback: T, token?: string, enabled = true): Resource<T> {
  const configured = Boolean(enabled && apiBase && path);
  const key = `${configured}:${path ?? ''}:${token ?? ''}`;
  const [result, setResult] = useState<(Resource<T> & { key: string }) | null>(null);
  const [retry, setRetry] = useState(0);
  useEffect(() => {
    const refresh = () => setRetry((value) => value + 1);
    window.addEventListener('online', refresh);
    return () => window.removeEventListener('online', refresh);
  }, []);
  useEffect(() => {
    const controller = new AbortController();
    if (!configured || !path) {
      return () => controller.abort();
    }
    void api<T>(path, token, controller.signal).then((data) => {
      if (!controller.signal.aborted) setResult({ key, data, loading: false, error: null, source: 'api' });
    }).catch((reason: unknown) => {
      if (!controller.signal.aborted) setResult({ key, data: fallback, loading: false, error: reason instanceof TypeError ? 'No se pudo conectar con la API.' : reason instanceof Error ? reason.message : 'No se pudieron consultar los datos.', source: 'local' });
    });
    return () => controller.abort();
  }, [path, fallback, token, configured, key, retry]);
  // Never show data belonging to a previous session while an effect is being cleaned up.
  return configured && result?.key === key ? result : { data: fallback, loading: configured, error: null, source: 'local' };
}

export type OfficialProgress = { level: number; xp: number; nextLevelXp: number; completedMissionIds: string[]; inProgressMissionIds: string[]; updatedAt?: string };
export type OfficialProfile = { id: string; name: string; email?: string; roles: string[]; level: number; xp: number; missionsCompleted: number; incidentsResolved: number };
export type Guide = { id: string; title: string; description: string; category: string; type: string; content?: string };
export type RemoteLevel = { id: string; title: string; description: string; order: number; unlocked: boolean; requiredMissionCodes: string[] };
export type RemoteAchievement = { id: string; title: string; description: string; unlocked: boolean; date?: string; criteriaDescription: string; xp: number };
const noGuides: Guide[] = [];
const noLevels: RemoteLevel[] = [];
const noAchievements: RemoteAchievement[] = [];

export function useMissions() {
  const { token } = useAuth();
  const resource = useResource<Mission[]>(endpoint('MISSIONS'), localMissions, token);
  return { ...resource, data: resource.data.map((mission) => ({ ...mission, content: mission.content ?? 'Consulta los objetivos y sigue el procedimiento autorizado.' })) };
}
export function useMission(id: string | undefined) {
  const { token } = useAuth();
  const path = endpoint('MISSIONS');
  return useResource<Mission | null>(id && path ? `${path}/${encodeURIComponent(id)}` : undefined, localMissions.find((m) => m.id === id) ?? null, token);
}
export function useProgress() {
  const { token } = useAuth();
  return useResource<OfficialProgress | null>(endpoint('PROGRESS'), null, token, Boolean(token));
}
export function useProfile() {
  const { token } = useAuth();
  return useResource<OfficialProfile | null>(endpoint('PROFILE'), null, token, Boolean(token));
}
export function useLevels() {
  const { token } = useAuth();
  const resource = useResource<RemoteLevel[]>(endpoint('LEVELS'), noLevels, token);
  const data: Level[] = resource.source === 'api' ? resource.data.map((level) => ({
    id: level.id, title: level.title, description: level.description, number: level.order,
    missionIds: level.requiredMissionCodes, status: level.unlocked ? 'desbloqueado' : 'bloqueado',
  })) : localLevels;
  return { ...resource, data };
}
export function useAchievements() {
  const { token } = useAuth();
  const resource = useResource<RemoteAchievement[]>(endpoint('ACHIEVEMENTS'), noAchievements, token);
  const data: Achievement[] = resource.source === 'api' ? resource.data.map((achievement) => ({
    ...achievement, requirement: achievement.criteriaDescription, obtainedAt: achievement.date,
    reward: `${achievement.xp} XP`,
  })) : localAchievements;
  return { ...resource, data };
}
export function useGuides() { return useResource<Guide[]>(endpoint('GUIDES'), noGuides); }
