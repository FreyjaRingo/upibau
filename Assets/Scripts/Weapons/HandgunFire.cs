using System.Collections;
using UnityEngine;

public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;
    [SerializeField] AudioSource emptyGunSound;
    [SerializeField] GameObject handgun;
    [SerializeField] Camera mainCamera;
    [SerializeField] float weaponRange = 50f;
    [SerializeField] ParticleSystem muzzleFlash;
    bool canFire = true;
    Animator gunAnimator;

    void Start()
    {
        gunAnimator = handgun.GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canFire)
        {
            canFire = false;
            if (GlobalAmmo.handgunAmmoCount <= 0)
            {
                StartCoroutine(EmptyGun());
            }
            else
            {
                StartCoroutine(FiringGun());
            }
        }
    }

    IEnumerator FiringGun()
    {
        gunFire.Play();
        if (muzzleFlash != null)
    {
        muzzleFlash.Play();
    }

        GlobalAmmo.handgunAmmoCount -= 1;
        gunAnimator.Play("HandgunFire");

        RaycastHit hit;
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, weaponRange))
        {
            TargetObject target = hit.transform.GetComponent<TargetObject>();
            if (target != null)
            {
                target.DestroyTarget();
            }
        }

        yield return new WaitForSeconds(0.3f);
        gunAnimator.Play("New State");
        yield return new WaitForSeconds(0.1f);
        canFire = true;
    }

    IEnumerator EmptyGun()
    {
        emptyGunSound.Play();
        yield return new WaitForSeconds(0.3f);
        canFire = true;
    }
}