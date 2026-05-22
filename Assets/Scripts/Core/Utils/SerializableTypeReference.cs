using System;
using UnityEditor;
using UnityEngine;

[Serializable]
public class SerializableTypeReference
{
#if UNITY_EDITOR
    [Tooltip("Buraya script dosyasını sürükle")]
    public MonoScript ScriptFile;
#endif

    [HideInInspector]
    public string AssemblyQualifiedName;

    public Type Type
    {
        get
        {
            if (string.IsNullOrEmpty(AssemblyQualifiedName)) return null;
            return Type.GetType(AssemblyQualifiedName);
        }
    }
}