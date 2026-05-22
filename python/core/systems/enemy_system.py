from ..fuzzy_moduel import FuzzyModule
import skfuzzy.control as ctrl

class EnemySystem(FuzzyModule):
    def build_variables(self):
        self.ops['accuracy'] = ctrl.Antecedent(self.universe, 'accuracy')
        self.ops['turn'] = ctrl.Antecedent(self.universe, 'turn')
        
        self.ops['tier'] = ctrl.Consequent(self.universe, 'tier')

        self.inputs = {'accuracy': self.ops['accuracy'], 'turn': self.ops['turn']}
        self.outputs = {'tier': self.ops['tier']}

        self._create_trapmf(self.ops['accuracy'], {
            'whiff': [0.0, 0.0, 0.2, 0.3],
            'poor': [0.2, 0.4, 0.4, 0.5],
            'average': [0.4, 0.6, 0.6, 0.7],
            'sharp': [0.6, 0.8, 0.8, 0.9],
            'aimbot': [0.85, 0.95, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['turn'], {
            'static':  [0.0, 0.0, 0.1, 0.2],
            'stable':  [0.15, 0.3, 0.3, 0.45],
            'active':  [0.4, 0.6, 0.6, 0.7],
            'twitchy': [0.65, 0.8, 0.8, 0.9],
            'spastic': [0.85, 0.95, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['tier'], {
            'fodder': [0.0, 0.0, 0.2, 0.3],
            'swarm': [0.25, 0.4, 0.4, 0.55],
            'soldier': [0.5, 0.65, 0.65, 0.8],
            'special': [0.75, 0.85, 0.85, 0.95],
            'boss': [0.9, 0.95, 1.0, 1.0]
        })

    def build_rules(self):
        acc, turn, tier = self.ops['accuracy'], self.ops['turn'], self.ops['tier']
        
        rules = [
            ctrl.Rule(acc['aimbot'] & turn['static'], tier['boss']),
            ctrl.Rule(acc['aimbot'] & turn['stable'], tier['boss']),
            ctrl.Rule(acc['aimbot'] & turn['active'], tier['special']),
            ctrl.Rule(acc['aimbot'] & (turn['twitchy'] | turn['spastic']), tier['special']),
            
            ctrl.Rule(acc['sharp'] & (turn['static'] | turn['stable']), tier['special']),
            ctrl.Rule(acc['sharp'] & turn['active'], tier['special']),
            ctrl.Rule(acc['sharp'] & (turn['twitchy'] | turn['spastic']), tier['soldier']),

            ctrl.Rule(acc['average'] & (turn['static'] | turn['stable']), tier['soldier']),
            ctrl.Rule(acc['average'] & turn['active'], tier['soldier']),
            ctrl.Rule(acc['average'] & (turn['twitchy'] | turn['spastic']), tier['swarm']),

            ctrl.Rule(acc['poor'] & (turn['static'] | turn['stable']), tier['fodder']),
            ctrl.Rule(acc['poor'] & turn['active'], tier['swarm']),
            ctrl.Rule(acc['poor'] & (turn['twitchy'] | turn['spastic']), tier['swarm']),

            ctrl.Rule(acc['whiff'] & (turn['static'] | turn['stable']), tier['fodder']),
            ctrl.Rule(acc['whiff'] & turn['active'], tier['fodder']),
            ctrl.Rule(acc['whiff'] & (turn['twitchy'] | turn['spastic']), tier['swarm']),
        ]
        
        self.simulation = ctrl.ControlSystemSimulation(ctrl.ControlSystem(rules))