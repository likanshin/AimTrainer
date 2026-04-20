using UnityEngine;
using System;

public class ShootingController : MonoBehaviour
{
    public static ShootingController Instance { get; private set; }

    [Header("References")]
    public Camera playerCamera;
    public Transform muzzlePoint;

    [Header("Shooting Settings")]
    public float fireRate = 0.15f;
    public float maxRayDistance = 100f;
    public LayerMask targetLayerMask;

    [Header("Visual Feedback")]
    public GameObject muzzleFlashPrefab;
    public float muzzleFlashDuration = 0.05f;
    public GameObject hitMarkerPrefab;
    public float hitMarkerDuration = 0.1f;

    [Header("Recoil")]
    public float recoilAmount = 1f;
    public float recoilRecoverySpeed = 5f;

    private float nextFireTime;
    private FPSController fpsController;
    private float currentRecoil;

    public event Action OnShotFired;
    public event Action OnTargetHit;
    public event Action OnTargetMissed;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        fpsController = GetComponent<FPSController>();

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;

        if (currentRecoil > 0)
        {
            currentRecoil = Mathf.Lerp(currentRecoil, 0f, Time.deltaTime * recoilRecoverySpeed);
        }

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        ScoreManager.Instance.RegisterShot();
        OnShotFired?.Invoke();
        AudioManager.Instance?.PlayShootSound();

        ShowMuzzleFlash();

        ApplyRecoil();

        Vector3 rayOrigin = playerCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0f));
        Vector3 rayDirection = playerCamera.transform.forward;

        Ray ray = new Ray(rayOrigin, rayDirection);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxRayDistance, targetLayerMask))
        {
            TargetBall target = hit.collider.GetComponent<TargetBall>();
            if (target == null)
            {
                target = hit.collider.GetComponentInParent<TargetBall>();
            }
            if (target != null)
            {
                target.OnHit();
                ScoreManager.Instance.RegisterHit();
                OnTargetHit?.Invoke();
                AudioManager.Instance?.PlayComboKillSound(ScoreManager.Instance.CurrentCombo);
                ShowHitMarker(hit.point);
                return;
            }
        }

        ScoreManager.Instance.RegisterMiss();
        OnTargetMissed?.Invoke();
    }

    void ShowMuzzleFlash()
    {
        if (muzzleFlashPrefab != null && muzzlePoint != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation);
            Destroy(flash, muzzleFlashDuration);
        }
    }

    void ShowHitMarker(Vector3 position)
    {
        if (hitMarkerPrefab != null)
        {
            GameObject marker = Instantiate(hitMarkerPrefab, position, Quaternion.identity);
            Destroy(marker, hitMarkerDuration);
        }
    }

    void ApplyRecoil()
    {
        currentRecoil = recoilAmount;
    }

    public float GetCurrentRecoil()
    {
        return currentRecoil;
    }
}