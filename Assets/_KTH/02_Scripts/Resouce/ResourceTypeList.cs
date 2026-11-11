using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceTypeList", menuName = "SO/Resource/TypeList")]
public class ResourceTypeList : ScriptableObject
{
    public List<ResourceType> list = new();
}