from ..fuzzy_moduel import FuzzyModule
import skfuzzy.control as ctrl

class PacingSystem(FuzzyModule):
    def build_variables(self):
        self.ops['power'] = ctrl.Antecedent(self.universe, 'power')
        self.ops['stress'] = ctrl.Antecedent(self.universe, 'stress')
        
        self.ops['pace'] = ctrl.Consequent(self.universe, 'pace')

        self.inputs = {'power': self.ops['power'], 'stress': self.ops['stress']}
        self.outputs = {'pace': self.ops['pace']}

        self._create_trapmf(self.ops['power'], {
            'critical': [0.0, 0.0, 0.2, 0.3],
            'weak': [0.2, 0.4, 0.4, 0.5],
            'capable': [0.4, 0.6, 0.6, 0.8],
            'overpowered': [0.7, 0.9, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['stress'], {
            'zen': [0.0, 0.0, 0.2, 0.3],
            'focused': [0.2, 0.5, 0.5, 0.7],
            'panicked': [0.6, 0.8, 1.0, 1.0]
        })

        self._create_trapmf(self.ops['pace'], {
            'onslaught': [0.0, 0.0, 0.15, 0.25],
            'intense': [0.2, 0.4, 0.4, 0.6],
            'steady': [0.5, 0.7, 0.7, 0.85],
            'respite': [0.8, 0.9, 1.0, 1.0]
        })

    def build_rules(self):
        pwr, strs, pace = self.ops['power'], self.ops['stress'], self.ops['pace']
        
        rules = [
            ctrl.Rule(pwr['overpowered'] & strs['zen'], pace['onslaught']),
            ctrl.Rule(pwr['overpowered'] & strs['focused'], pace['onslaught']),
            ctrl.Rule(pwr['overpowered'] & strs['panicked'], pace['intense']),

            ctrl.Rule(pwr['capable'] & strs['zen'], pace['intense']),
            ctrl.Rule(pwr['capable'] & strs['focused'], pace['steady']),
            ctrl.Rule(pwr['capable'] & strs['panicked'], pace['steady']),

            ctrl.Rule(pwr['weak'] & strs['zen'], pace['steady']),
            ctrl.Rule(pwr['weak'] & strs['focused'], pace['respite']),
            ctrl.Rule(pwr['weak'] & strs['panicked'], pace['respite']),

            ctrl.Rule(pwr['critical'] & strs['zen'], pace['respite']),
            ctrl.Rule(pwr['critical'] & strs['focused'], pace['respite']),
            ctrl.Rule(pwr['critical'] & strs['panicked'], pace['respite']),
        ]
        
        self.simulation = ctrl.ControlSystemSimulation(ctrl.ControlSystem(rules))