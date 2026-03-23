using System.Collections;
using UnityEngine;

public class PistolAmmoCollect : MonoBehaviour
{
    [SerializeField] AudioSource ammoCollectSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    IEnumerator OnTriggerEnter(Collider other)
    {
        // 1. Matikan visual dan tabrakan agar seolah-olah hilang
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<BoxCollider>().enabled = false;

        // 2. Mainkan suara dan tambah peluru
        ammoCollectSound.Play();
        GlobalAmmo.handgunAmmoCount += 10;

        // 3. Tunggu selama 5 detik (atau durasi yang diinginkan)
        yield return new WaitForSeconds(5);

        // 4. Munculkan kembali
        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<BoxCollider>().enabled = true;
    }
}
