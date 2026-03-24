using UnityEngine;

[CreateAssetMenu(fileName = "New Projectile", menuName = "Projectile")]
public class Projectile : ScriptableObject
{
    public float projSpeedMulti = 1f;
    public float recoilEffect = 0f;

    public bool gravity = true;
}
