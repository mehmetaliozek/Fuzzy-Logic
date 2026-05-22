import skfuzzy as fuzz
import numpy as np

class FuzzyModule:
    def __init__(self, universe_range=np.arange(0, 1.01, 0.01)):
        self.universe = universe_range
        self.inputs = {}
        self.outputs = {}
        self.ops = {}
        self.simulation = None

        self.build_variables()
        self.build_rules()

    def build_variables(self):
        raise NotImplementedError("Her modül kendi değişkenlerini tanımlamalıdır.")

    def build_rules(self):
        raise NotImplementedError("Her modül kendi kurallarını tanımlamalıdır.")

    def _create_trapmf(self, variable, descriptors):
        for label, params in descriptors.items():
            variable[label] = fuzz.trapmf(self.universe, params)

    def compute(self, **inputs):
        for key, value in inputs.items():
            if key in self.ops:
                self.simulation.input[key] = value

        self.simulation.compute()
        
        results = {}
        for out_name in self.outputs.keys():
            results[out_name] = self.simulation.output[out_name]
        
        return results