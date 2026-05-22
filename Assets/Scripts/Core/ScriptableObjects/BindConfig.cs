using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Configs/Bind Config")]
public class BindConfig : ScriptableObject
{
    public List<SerializableTypeReference> BindTypes;

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (BindTypes == null) return;

        foreach (var item in BindTypes)
        {
            if (item.ScriptFile != null)
            {
                var type = item.ScriptFile.GetClass();
                if (type != null)
                {
                    item.AssemblyQualifiedName = type.AssemblyQualifiedName;
                }
            }
        }
#endif
    }
}