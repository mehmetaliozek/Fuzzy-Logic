from ..fuzzy_moduel import FuzzyModule
import skfuzzy.control as ctrl

class ResourceSystem(FuzzyModule):
    def build_variables(self):
        self.ops['health'] = ctrl.Antecedent(self.universe, 'health')
        self.ops['ammo'] = ctrl.Antecedent(self.universe, 'ammo')
        
        self.ops['urgency'] = ctrl.Consequent(self.universe, 'urgency')
        self.ops['loot_mix'] = ctrl.Consequent(self.universe, 'loot_mix')

        self.inputs = {'health': self.ops['health'], 'ammo': self.ops['ammo']}
        self.outputs = {'urgency': self.ops['urgency'], 'loot_mix': self.ops['loot_mix']}

        self._create_trapmf(self.ops['health'], {
            'dying': [0.0, 0.0, 0.15, 0.25],
            'critical': [0.15, 0.30, 0.30, 0.45],
            'injured': [0.35, 0.50, 0.50, 0.65],
            'healthy': [0.55, 0.75, 0.75, 0.90],
            'intact': [0.80, 0.95, 1.0, 1.0]
        })
       
        self._create_trapmf(self.ops['ammo'], {
            'empty': [0.0, 0.0, 0.1, 0.2],
            'scarce': [0.1, 0.3, 0.3, 0.5],
            'moderate': [0.4, 0.6, 0.6, 0.8],
            'plenty': [0.7, 0.85, 0.85, 0.95],
            'loaded': [0.9, 0.95, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['urgency'], {
            'ignore': [0.0, 0.0, 0.2, 0.3],
            'low': [0.2, 0.4, 0.4, 0.6],
            'medium': [0.4, 0.6, 0.6, 0.8],
            'high': [0.6, 0.8, 0.8, 0.9],
            'critical': [0.85, 0.95, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['loot_mix'], {
            'pure_ammo': [0.0, 0.0, 0.2, 0.35],
            'ammo_lean': [0.25, 0.4, 0.4, 0.55],
            'hybrid': [0.45, 0.5, 0.5, 0.55],
            'health_lean': [0.45, 0.6, 0.6, 0.75],
            'pure_health': [0.65, 0.8, 1.0, 1.0]
        })
    
    
    def build_rules(self):
        h, a = self.ops['health'], self.ops['ammo']
        u, m = self.ops['urgency'], self.ops['loot_mix']
        
        rules = [
            ctrl.Rule(h['dying'] & a['empty'],    (u['critical'], m['hybrid'])),
            ctrl.Rule(h['dying'] & a['scarce'],   (u['critical'], m['health_lean'])),
            ctrl.Rule(h['dying'] & a['moderate'], (u['critical'], m['pure_health'])),
            ctrl.Rule(h['dying'] & a['plenty'],   (u['critical'], m['pure_health'])),
            ctrl.Rule(h['dying'] & a['loaded'],   (u['critical'], m['pure_health'])),

            ctrl.Rule(h['critical'] & a['empty'],    (u['critical'], m['hybrid'])),
            ctrl.Rule(h['critical'] & a['scarce'],   (u['high'], m['hybrid'])),
            ctrl.Rule(h['critical'] & a['moderate'], (u['high'], m['health_lean'])),
            ctrl.Rule(h['critical'] & a['plenty'],   (u['high'], m['pure_health'])),
            ctrl.Rule(h['critical'] & a['loaded'],   (u['high'], m['pure_health'])),

            ctrl.Rule(h['injured'] & a['empty'],    (u['high'], m['pure_ammo'])),
            ctrl.Rule(h['injured'] & a['scarce'],   (u['medium'], m['ammo_lean'])),
            ctrl.Rule(h['injured'] & a['moderate'], (u['medium'], m['hybrid'])),
            ctrl.Rule(h['injured'] & a['plenty'],   (u['medium'], m['health_lean'])),
            ctrl.Rule(h['injured'] & a['loaded'],   (u['medium'], m['pure_health'])),

            ctrl.Rule(h['healthy'] & a['empty'],    (u['high'], m['pure_ammo'])),
            ctrl.Rule(h['healthy'] & a['scarce'],   (u['medium'], m['ammo_lean'])),
            ctrl.Rule(h['healthy'] & a['moderate'], (u['low'], m['ammo_lean'])),
            ctrl.Rule(h['healthy'] & a['plenty'],   (u['ignore'], m['hybrid'])),
            ctrl.Rule(h['healthy'] & a['loaded'],   (u['ignore'], m['pure_health'])),

            ctrl.Rule(h['intact'] & a['empty'],    (u['critical'], m['pure_ammo'])),
            ctrl.Rule(h['intact'] & a['scarce'],   (u['medium'], m['pure_ammo'])),
            ctrl.Rule(h['intact'] & a['moderate'], (u['low'], m['pure_ammo'])),
            ctrl.Rule(h['intact'] & a['plenty'],   (u['ignore'], m['pure_ammo'])),
            ctrl.Rule(h['intact'] & a['loaded'],   (u['ignore'], m['pure_ammo'])),
        ]
        
        self.simulation = ctrl.ControlSystemSimulation(ctrl.ControlSystem(rules))