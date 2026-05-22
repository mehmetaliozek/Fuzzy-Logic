import matplotlib.pyplot as plt
import numpy as np

class Visualizer:
    def __init__(self):
        # Skfuzzy'nin renkli dolgularının bozulmaması için varsayılan stili kullanıyoruz
        plt.style.use('default')
        # Arka planı biraz daha modern yapmak için grid ekleyelim
        plt.rcParams['axes.grid'] = True
        plt.rcParams['grid.alpha'] = 0.3

    def plot_variable(self, fuzzy_var, title="Üyelik Fonksiyonları"):
        """
        Bulanık değişkeni Skfuzzy'nin kendi motoruyla çizer.
        """
        try:
            # 1. Kütüphaneye çizdirip Figür objesini yakalıyoruz
            # ax parametresi vermiyoruz, o kendi en uygun şekilde yaratıyor.
            fig = fuzzy_var.view(sim=None)
            
            # 2. Yakaladığımız figürün üzerine başlık ekliyoruz
            if fig:
                fig.suptitle(title, fontsize=14, fontweight='bold')
                plt.show(block=True)
            else:
                plt.show(block=True)
                
        except Exception as e:
            print(f"[HATA] Değişken çizilemedi: {e}")

    def plot_active_decision(self, system_instance, output_name, inputs, title="Anlık Karar Analizi"):
        """
        Sistemi çalıştırır ve sonucun hangi aralığa düştüğünü
        Skfuzzy'nin boyalı grafiği ile gösterir.
        """
        try:
            # Önce hesaplama yap
            system_instance.compute(**inputs)
            
            if output_name not in system_instance.ops:
                print(f"[HATA] '{output_name}' çıktısı bulunamadı.")
                return
            
            output_var = system_instance.ops[output_name]
            simulation = system_instance.simulation

            # Skfuzzy'ye çizdir ve figürü yakala
            fig = output_var.view(sim=simulation)
            
            if fig:
                # Başlık
                input_str = ", ".join([f"{k}={v}" for k,v in inputs.items()])
                fig.suptitle(f"{title}: {output_name.upper()}\n({input_str})", fontsize=11)
                
                # Figürün içindeki eksene (ax) ulaşıp sonucu yazdıralım
                if len(fig.axes) > 0:
                    ax = fig.axes[0]
                    result_val = simulation.output[output_name]
                    
                    # Sonucu grafiğin sol üst köşesine kutucuk içinde yaz
                    ax.text(0.05, 0.95, f"SONUÇ: {result_val:.3f}", 
                           transform=ax.transAxes, 
                           fontsize=10, fontweight='bold', 
                           bbox=dict(facecolor='white', alpha=0.9, edgecolor='red'))
                
                plt.show(block=True)
            else:
                plt.show(block=True)
            
        except Exception as e:
            print(f"[HATA] Karar grafiği çizilemedi: {e}")

    def plot_surface_3d(self, system_instance, input_x, input_y, output_name, title="3D Karar Yüzeyi"):
        """
        3D yüzey grafiği (Bu kısım manuel hesaplama gerektirdiği için fig/ax'i biz yaratıyoruz)
        """
        try:
            resolution = 30
            
            x_vals = np.linspace(0, 1, resolution)
            y_vals = np.linspace(0, 1, resolution)
            X, Y = np.meshgrid(x_vals, y_vals)
            Z = np.zeros_like(X)

            print(f"[RENDER] 3D Yüzey Hesaplanıyor: {title}...")

            for i in range(resolution):
                for j in range(resolution):
                    inputs = {input_x: X[i, j], input_y: Y[i, j]}
                    try:
                        res = system_instance.compute(**inputs)
                        Z[i, j] = res.get(output_name, 0.0)
                    except:
                        Z[i, j] = 0.0

            fig = plt.figure(figsize=(10, 7))
            ax = fig.add_subplot(111, projection='3d')
            
            surf = ax.plot_surface(X, Y, Z, cmap='viridis', 
                                 edgecolor='none', alpha=0.9, antialiased=True)

            ax.set_xlabel(f'\n{input_x.upper()}', fontsize=10, fontweight='bold')
            ax.set_ylabel(f'\n{input_y.upper()}', fontsize=10, fontweight='bold')
            ax.set_zlabel(f'\n{output_name.upper()}', fontsize=10, fontweight='bold')
            ax.set_title(title, fontsize=12)
            
            ax.view_init(elev=30, azim=225)
            fig.colorbar(surf, ax=ax, shrink=0.5, aspect=12)
            plt.show()

        except Exception as e:
            print(f"[HATA] 3D Grafik Hatası: {e}")

    def plot_heatmap(self, system_instance, input_x, input_y, output_name, title="2D Isı Haritası"):
        """
        2D Isı haritası
        """
        try:
            resolution = 40
            x_vals = np.linspace(0, 1, resolution)
            y_vals = np.linspace(0, 1, resolution)
            X, Y = np.meshgrid(x_vals, y_vals)
            Z = np.zeros_like(X)

            print(f"[RENDER] Isı Haritası Hesaplanıyor: {title}...")

            for i in range(resolution):
                for j in range(resolution):
                    inputs = {input_x: X[i, j], input_y: Y[i, j]}
                    res = system_instance.compute(**inputs)
                    Z[i, j] = res.get(output_name, 0.0)

            plt.figure(figsize=(8, 6))
            cp = plt.contourf(X, Y, Z, levels=20, cmap='inferno')
            plt.colorbar(cp, label=f"{output_name}")
            
            plt.xlabel(input_x.upper())
            plt.ylabel(input_y.upper())
            plt.title(title, fontweight='bold')
            plt.show()

        except Exception as e:
            print(f"[HATA] Isı Haritası Hatası: {e}")