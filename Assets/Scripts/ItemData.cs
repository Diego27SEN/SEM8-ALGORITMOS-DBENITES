using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public string nombre;
    public int id;
    [TextArea] public string descripcion;
}
