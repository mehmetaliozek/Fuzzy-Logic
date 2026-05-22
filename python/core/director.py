from core.systems import *
from core.visualizer import Visualizer

class Director:
    def __init__(self):
        self.resource_sys = ResourceSystem()
        self.enemy_sys = EnemySystem()
        self.pacing_sys = PacingSystem()
        self.vis = Visualizer()

    def calculate_fuzzy_decision(self, health: float, ammo: float, accuracy: float, turn: float) -> dict:
        res_data = self.resource_sys.compute(health=health, ammo=ammo)
        loot_action, loot_item = self._resolve_loot(res_data['urgency'], res_data['loot_mix'])
        
        # 1. Üyelik Fonksiyonlarını Gör
        # self.vis.plot_variable(self.resource_sys.ops['health'])
        # self.vis.plot_variable(self.resource_sys.ops['ammo'])

        # # 2. 3D Karar Uzayını Gör (Tüm olası durumlar)
        # self.vis.plot_surface_3d(self.enemy_sys, 'accuracy', 'turn', 'tier', title="Düşman Zorluk Seviyesi (Tier)")

        # # 3. Isı Haritası ile Analiz Et
        # self.vis.plot_heatmap(self.pacing_sys, 'power', 'stress', 'pace', title="Oyun Temposu (Pacing) Haritası")

        # fake_inputs = {'health': health, 'ammo': ammo}
        # self.vis.plot_active_decision(self.resource_sys, 'urgency', fake_inputs, title="Kritik Durum Analizi")
        # self.vis.plot_active_decision(self.resource_sys, 'loot_mix', fake_inputs, title="Loot Tipi Analizi")

        enm_data = self.enemy_sys.compute(accuracy=accuracy, turn=turn)
        enemy_prefab = self._resolve_enemy(enm_data['tier'])

        player_power = (health * 0.6) + (ammo * 0.4)
        player_stress = (turn * 0.7) + ((1.0 - accuracy) * 0.3)
        
        pace_data = self.pacing_sys.compute(power=player_power, stress=player_stress)
        
        spawn_interval = 2.0 + (pace_data['pace'] * 18.0)

        return {
            "action": {
                "spawn_loot": loot_action,
                "loot_item": loot_item,
                "spawn_enemy": enemy_prefab,
                "next_wave_delay": round(spawn_interval, 2)
            },
            "metrics": {
                "urgency": round(res_data['urgency'], 2),
                "loot_mix": round(res_data['loot_mix'], 2),
                "difficulty_tier": round(enm_data['tier'], 2),
                "intensity": round(1.0 - pace_data['pace'], 2),
                "player_stress": round(player_stress, 2)
            }
        }

    
    def _resolve_loot(self, urgency: float, mix: float):
        should_spawn = urgency > 0.35
        
        if not should_spawn:
            return False, "NONE"
            
        if mix <= 0.35:   return True, "AMMO_BOX"
        elif mix <= 0.45: return True, "AMMO_BOX"
        elif mix <= 0.55: return True, "SURVIVAL_KIT"
        elif mix <= 0.65: return True, "MEDKIT"
        else:             return True, "MEDKIT"

    def _resolve_enemy(self, tier: float) -> str:
        if tier <= 0.25:   return "ZOMBIE"
        elif tier <= 0.45: return "ZOMBIE"
        elif tier <= 0.70: return "SPECIAL"
        elif tier <= 0.85: return "SPECIAL"
        else:              return "SPECIAL"