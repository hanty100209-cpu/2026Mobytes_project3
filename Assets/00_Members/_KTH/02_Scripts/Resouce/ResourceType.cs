using UnityEngine;

[CreateAssetMenu(fileName = "ResourceType", menuName = "SO/Resource/ResourceType")]
public class ResourceType : ScriptableObject
{
    public string resourceName;
    public Sprite sprite;
    public int initValue;
    
    public string MainBalanceSaveKey => $"main.resource.{resourceName}";
}