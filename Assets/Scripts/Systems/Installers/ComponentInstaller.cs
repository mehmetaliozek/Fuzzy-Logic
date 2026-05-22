using UnityEngine;
using Zenject;

public class ComponentInstaller : MonoInstaller
{
    [SerializeField] private BindConfig _config;

    public override void InstallBindings()
    {
        if (_config == null) return;

        foreach (var typeRef in _config.BindTypes)
        {
            System.Type targetType = typeRef.Type;

            if (targetType == null)
            {
                Debug.LogWarning("Type bulunamadı veya script boş bırakılmış.");
                continue;
            }

            var component = GetComponent(targetType);

            if (component != null)
            {
                Container.BindInterfacesAndSelfTo(targetType).FromInstance(component).AsSingle();
            }
            else
            {
                Debug.LogError($"Bu objede '{targetType.Name}' scripti ekli değil! Bind yapılamadı.");
            }
        }
    }
}