using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "New Gun", menuName = "Gun")]
public class Gun : ScriptableObject
{
    [Header("Gun Stats: Name/Floats")]
    public string gunName;
    public float recoilVert = 0f;
    public float recoilHoriz = 0f;
    public float maxRecoilVert = 25f;
    public float maxRecoilHoriz = 25f;
    public float recoilRecoverySpeed = 5f;
    public float projectileSpeed = 10f;
    public float timeBTR = 0f; // Time Between Rounds
    public float timeBTG = 0f; // Time Between Grapples
    public int totalRdsMax = 30; // Max rounds
    public int RPS = 1; // Round Per Shot
    public float timeBTWB = 0f; // Time between bullets (for burst guns, if not burst, use 0)
    public float timeToReload = 0.5f; // Reload Time
    public float upSpread = 0f; // Vertical up spread
    public float dwnSpread = 0f; // Vertical down spread
    public float lSpread = 0f; // Left spread
    public float rSpread = 0f; // Right spread
    public float maxRayNge = 500f; // Please dont judge I thought the name was funny
    public float baseZoomMulti = 1f;
    public float adsZoomMulti = 1.5f;
    public float adsSwapSpeed = 5f;
    public float adsSpreadMulti = 0.5f;
    public float adsSpeedMulti = 0.9f;
    public float adsJumpMulti = 1f;

    [Header("Gun Stats: Bools")]
    public bool holdDownFire = true; // Used for automatic or hold down firing system
    public bool heldDown = false; // Used when using holdDownFire == false to see if the button is held
    public bool projectileBased = true;
    public bool usesAmmo = true;
    public bool fromGunView = false;
    public bool shotgun = false;
    public bool lsrExp = false;
    public bool shootToReload = true;

    [Header("Grapple Stats: Bools")]
    public bool hasGrapple = false;
    public bool grappleShot = false;
    public bool grappleSwing = false;

    [Header("Effects")]
    public float jmpForceMod = 1f;
    public float spdForceMod = 1f;
}