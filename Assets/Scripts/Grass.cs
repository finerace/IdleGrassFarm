using System;
using UnityEngine;

public class Grass : MonoBehaviour
{
    public GrassType type;
    
    public Action<Grass> onMow;

    public void Mow()
    {
        onMow?.Invoke(this);
    }
    
    public enum GrassType
    {
        GreenGrass,
        BlueGrass
    }
}