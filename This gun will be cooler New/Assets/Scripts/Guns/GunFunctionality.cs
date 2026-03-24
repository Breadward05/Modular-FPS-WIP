using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunFunctionality : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] Camera fpsCam;
    public Gun gun;
    [SerializeField] Projectile proj;

    [SerializeField] GameObject player;
    [SerializeField] GameObject firePoint; // point where the bullets come from
    [SerializeField] GameObject bullet; // projectile prefab
    [SerializeField] GameObject impactFX; // impact prefab
    [SerializeField] TrailRenderer projTrail; // trail for raycast firing

    [SerializeField] Transform baseWeaponPosition; // normal weapon position
    [SerializeField] Transform adsWeaponPosition; // weapon position when aiming down sights

    private PlayerMovement plMove;

    [Header("InputReferences")] // used to read input
    [SerializeField] InputActionReference fire;
    [SerializeField] InputActionReference altFire;
    [SerializeField] InputActionReference grapple;

    [SerializeField] InputActionReference reload;

    [Header("Current Gun Stats | Number Values")]
    [SerializeField] int totalRds = 15; // Total (current) rounds
    
    [SerializeField] int bulSpent = 0;
    [SerializeField] float curRecoilVert = 0f;
    [SerializeField] float curRecoilHoriz = 0f;

    private Transform gunPos;

    private bool needsReload = false;
    private bool reloading = false;
    private bool canShoot = true;

    private bool heldDown = false; // Used when using gun.holdDownFire == false to see if the button is held

    public bool isADS = false;

    private bool canGrapple = false;

    private void Awake()
    {
        // initializes objects
        fpsCam = GetComponentInParent<Camera>();
        player = GameObject.FindGameObjectWithTag("Player");

        plMove = GetComponentInParent<PlayerMovement>();

        totalRds = gun.totalRdsMax;

        gunPos = GetComponent<Transform>();

        if (proj.gravity == false)
        {
            bullet.GetComponent<Rigidbody>().useGravity = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (gun.holdDownFire && fire.action.ReadValue<float>() == 0) // checks if the button is being held
        {
            heldDown = false;
        }

        if (fire.action.ReadValue<float>() > 0 && ((!heldDown && !gun.holdDownFire) || (gun.holdDownFire)))
        {
            if (!needsReload && canShoot && !reloading)
            {
                StartCoroutine(Shoot());
            }
            else if (gun.shootToReload && !reloading && needsReload)
            {
                StartCoroutine(Reload());
            }
        }

        if (altFire.action.ReadValue<float>() > 0)
        {
            isADS = true;
            AimDownSights(gun.adsZoomMulti, adsWeaponPosition);
        }
        else
        {
            isADS = false;
            AimDownSights(gun.baseZoomMulti, baseWeaponPosition);
        }

        if (reload.action.ReadValue<float>() > 0)
        {
            StartCoroutine(Reload());
        }

        if (grapple.action.ReadValue<float>() > 0 && gun.hasGrapple && canGrapple)
        {
            StartCoroutine(Grapple());
        }
    }

    private void FixedUpdate()
    {
        RecoverRecoil();
    }

    public IEnumerator Shoot()
    {
        canShoot = false;

        if (gun.holdDownFire)
        {
            heldDown = true;
        }
        if (gun.projectileBased)
        {
            for (int i = 0; i < gun.RPS; i++) // shoots a bullet for each RPS (rounds per shot)
            {
                // gets random bullet spray patterns
                float sprRadV = Random.Range(-gun.dwnSpread, gun.upSpread);
                float sprRadH = Random.Range(-gun.lSpread, gun.rSpread);

                bulSpent++;
                if (gun.fromGunView) // if the bullets come from the gun
                {
                    InstBullet(sprRadV, sprRadH, firePoint.transform); // Instantiates bullets from gun
                }
                else // if the bullets come from the camera
                {
                    InstBullet(sprRadV, sprRadH, fpsCam.transform);
                }

                yield return new WaitForSeconds(gun.timeBetweenBullets); // runs for loop again if burst weapon/shotgun
            }
        }
        else // raycast shooting
        {
            for (int y = 0; y < gun.RPS; y++)
            {
                float sprRadV = Random.Range(-gun.dwnSpread, gun.upSpread);
                float sprRadH = Random.Range(-gun.lSpread, gun.rSpread);

                bulSpent++;
                if (gun.fromGunView)
                {
                    RayShoot(sprRadV, sprRadH, firePoint.transform);
                }
                else
                {
                    RayShoot(sprRadV, sprRadH, fpsCam.transform);
                }
            }
        }
        if (gun.usesAmmo)
        {
            totalRds -= gun.RPS;
            if (totalRds < 1)
            {
                needsReload = true;
            }
        }
        yield return new WaitForSeconds(gun.timeBTR);
        canShoot = true;
    }

    private void InstBullet(float vAngle, float hAngle, Transform instPoint)
    {
        Vector3 target = RayCheckCollision(instPoint); // the point the player (or player's gun) is looking at

        Vector3 shootDir = CalculateDir(target, hAngle, vAngle, instPoint); // calculates the final direction for the bullet

        GameObject b = Instantiate(bullet, firePoint.transform.position, Quaternion.identity); // creates the bullet at the chosen position

        b.transform.forward = shootDir.normalized; // sets the front of the projectile to the direction it is supposed to be fired

        b.GetComponent<Rigidbody>().AddForce(shootDir.normalized * proj.projSpeedMulti * gun.projectileSpeed, ForceMode.Impulse); // pushes the projectile forward

        // checks if the gun is a shotgun, if so, only add recoil when each shot (or burst of shots) are finished
        if (gun.shotgun == true && bulSpent == gun.RPS)
        {
            Recoil();
            bulSpent = 0;
        }
        else if (gun.shotgun == false)
        {
            Recoil();
        }

        Destroy(b, 15f);
    }

    private void RayShoot(float vAngle, float hAngle, Transform instPoint)
    {
        RaycastHit hit;

        Vector3 target = RayCheckCollision(instPoint);

        Vector3 shootDir = CalculateDir(target, hAngle, vAngle, instPoint);
        if (Physics.Raycast(instPoint.position, shootDir, out hit, gun.maxRayNge))
        {
            TrailRenderer tr = Instantiate(projTrail, instPoint.position, Quaternion.identity); // creates the tracer for the projectile

            StartCoroutine(RaycastTracer(tr, hit));

            GameObject FX = Instantiate(impactFX, hit.point, Quaternion.LookRotation(hit.normal)); // creates the bullet hit effect
            Destroy(FX, 2f);
        }

        // checks if the gun is a shotgun, if so, only add recoil when each shot (or burst of shots) are finished
        if (gun.shotgun == true && bulSpent == gun.RPS)
        {
            Recoil();
            bulSpent = 0;
        }
        else if (gun.shotgun == false)
        {
            Recoil();
        }
    }

    // sends a tracer on the path that the raycast went
    private IEnumerator RaycastTracer(TrailRenderer tr, RaycastHit hit)
    {
        float time = 0f;
        Vector3 startPosition = firePoint.transform.position;

        while (time < 1) // moves the tracer
        {
            tr.transform.position = Vector3.Lerp(startPosition, hit.point, time);
            time += Time.deltaTime / tr.time;

            yield return null;
        }

        tr.transform.position = hit.point;
    }

    // adds recoil and checks to see if it hit max
    private void Recoil()
    {
        // add recoil
        curRecoilHoriz += Random.Range(-gun.recoilHoriz, gun.recoilHoriz);
        curRecoilVert += Random.Range(0f, gun.recoilVert);

        if (Mathf.Abs(curRecoilHoriz) > gun.maxRecoilHoriz) // checks if horizontal recoil has reached maximum
        {
            if(curRecoilHoriz < 0f) // checks if recoil reached negative or positive max
            {
                curRecoilHoriz = -gun.maxRecoilHoriz;
            }
            else
            {
                curRecoilHoriz = gun.maxRecoilHoriz;
            }
        }
        if (Mathf.Abs(curRecoilVert) > gun.maxRecoilVert)
        {
            if (curRecoilVert < 0f)
            {
                curRecoilVert = -gun.maxRecoilVert;
            }
            else
            {
                curRecoilVert = gun.maxRecoilVert;
            }
        }
    }

    
    private Vector3 RayCheckCollision(Transform rayInstPoint)
    {
        Ray ray = new Ray(rayInstPoint.position, rayInstPoint.forward);
        RaycastHit hit;

        Vector3 target;
        if (Physics.Raycast(ray, out hit, gun.maxRayNge)) // checks if the player is looking at an object
        {
            target = hit.point; // sets the collision point to the target
        }
        else
        {
            target = ray.GetPoint(gun.maxRayNge); // sets target to point far ahead in the direction the player is looking
        }

        return target;
    }
    
    // calculates the final directions of the ray/projectile
    private Vector3 CalculateDir(Vector3 target, float hAngle, float vAngle, Transform instPoint)
    {
        Vector3 dirWithoutSpread = target - instPoint.position; // gets a direction for the bullet to travel

        Vector3 dirWithSpread = dirWithoutSpread + new Vector3(hAngle + curRecoilHoriz, vAngle + curRecoilVert, 0); // changes the given direction to one taking recoil/spread into account

        return dirWithSpread;
    }

    // brings the gun back to the original aim over time
    private void RecoverRecoil()
    {
        // smoothly returns the amount of built up recoil close to zero
        curRecoilHoriz = Mathf.Lerp(curRecoilHoriz, 0f, gun.recoilRecoverySpeed);
        curRecoilVert = Mathf.Lerp(curRecoilVert, 0f, gun.recoilRecoverySpeed);
    }

    private void AimDownSights(float zoomAMT, Transform targetPos)
    {
        // Moves gun in front of the camera, to allow use of iron sights/scope
        gunPos.localPosition = Vector3.Lerp(gunPos.localPosition, targetPos.localPosition, gun.adsSwapSpeed * Time.deltaTime);
        this.transform.localPosition = gunPos.localPosition;

        // FOV Change | accounts for sprinting FOV change
        if (plMove.isSprinting)
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, plMove.sprintFOV * (1 / zoomAMT), gun.adsSwapSpeed * Time.deltaTime);
        }
        else
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, plMove.walkFOV * (1 / zoomAMT), gun.adsSwapSpeed * Time.deltaTime);
        }
    }

    // Grappling (To be added)
    public IEnumerator Grapple()
    {
        canGrapple = false;
        yield return new WaitForSeconds(gun.timeBTG);
        canGrapple = true;
    }

    // Reloads the gun
    public IEnumerator Reload()
    {
        canShoot = false;
        reloading = true;
        yield return new WaitForSeconds(gun.timeToReload); // pause as long as the reload takes
        totalRds = gun.totalRdsMax;
        reloading = false;
        needsReload = false;
        canShoot = true;
    }
}