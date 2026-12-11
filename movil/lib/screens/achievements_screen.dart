import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/data/mock_data.dart';
import 'package:ti_soporte_accion/models/achievement.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/custom_bottom_nav.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';

/// Catálogo de logros con estados explícitos y recompensas educativas.
class AchievementsScreen extends StatelessWidget {
  const AchievementsScreen({super.key});

  static const String routeName = '/achievements';

  @override
  Widget build(BuildContext context) {
    final achievements = MockData.achievements;
    final unlocked = achievements.where((item) => item.unlocked).length;
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
        child: SafeArea(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: <Widget>[
              Padding(
                padding: const EdgeInsets.fromLTRB(20, 20, 20, 12),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: <Widget>[
                    Text('Logros', style: AppTypography.heading(24)),
                    const SizedBox(height: 4),
                    Text(
                      '$unlocked de ${achievements.length} insignias desbloqueadas',
                      style: AppTypography.label(14),
                    ),
                  ],
                ),
              ),
              Expanded(
                child: ListView.separated(
                  padding: const EdgeInsets.fromLTRB(20, 0, 20, 108),
                  itemCount: achievements.length,
                  separatorBuilder: (_, _) => const SizedBox(height: 12),
                  itemBuilder: (context, index) => _AchievementCard(
                    achievement: achievements[index],
                    onTap: () => Navigator.of(context).pushNamed(
                      '/achievement-detail',
                      arguments: achievements[index].id,
                    ),
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
      bottomNavigationBar: CustomBottomNav(
        currentIndex: 2,
        onTap: (index) {
          const routes = <String>[
            '/home',
            '/missions',
            '/achievements',
            '/profile',
          ];
          if (index != 2) Navigator.of(context).pushReplacementNamed(routes[index]);
        },
      ),
    );
  }
}

class _AchievementCard extends StatelessWidget {
  const _AchievementCard({required this.achievement, required this.onTap});

  final Achievement achievement;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final unlocked = achievement.unlocked;
    final accent = unlocked ? AppColors.purple : AppColors.border;
    return NovaPanel(
      accent: accent,
      onTap: onTap,
      child: Row(
        children: <Widget>[
          Container(
            width: 48,
            height: 48,
            decoration: BoxDecoration(
              color: accent.withValues(alpha: .18),
              borderRadius: BorderRadius.circular(AppColors.radiusSmall),
            ),
            child: Icon(
              unlocked ? achievement.icon : Icons.lock_outline_rounded,
              color: unlocked ? AppColors.purple : AppColors.textSecondary,
            ),
          ),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: <Widget>[
                Text(achievement.title, style: AppTypography.heading(16, weight: FontWeight.w600)),
                const SizedBox(height: 4),
                Text(achievement.description, style: AppTypography.label(12)),
                const SizedBox(height: 8),
                Wrap(
                  spacing: 8,
                  runSpacing: 6,
                  children: <Widget>[
                    _StateChip(unlocked: unlocked),
                    Text('${achievement.xp} XP', style: AppTypography.pixel(8)),
                  ],
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}

class _StateChip extends StatelessWidget {
  const _StateChip({required this.unlocked});
  final bool unlocked;

  @override
  Widget build(BuildContext context) {
    final color = unlocked ? AppColors.success : AppColors.warning;
    return Semantics(
      label: unlocked ? 'Logro desbloqueado' : 'Logro pendiente',
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: <Widget>[
          Icon(unlocked ? Icons.verified_rounded : Icons.schedule_rounded, size: 15, color: color),
          const SizedBox(width: 4),
          Text(unlocked ? 'Desbloqueado' : 'Pendiente', style: AppTypography.label(11, color: color)),
        ],
      ),
    );
  }
}
