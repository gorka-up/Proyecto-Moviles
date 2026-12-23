using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MobileShoot : MonoBehaviour
{
    [SerializeField] private GameObject prefabMovil;
    [SerializeField] private float fuerzaDisparo = 500f;
    [SerializeField] private Camera camaraAR;
    public bool isStunned = false;

    private void Start()
    {
        if (camaraAR == null)
        {
            camaraAR = Camera.main;
        }
    }

    private void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (isStunned || prefabMovil == null || camaraAR == null) return;

        Vector3 spawnPos = camaraAR.transform.position + camaraAR.transform.forward * 0.2f;
        GameObject proyectil = Instantiate(prefabMovil, spawnPos, camaraAR.transform.rotation);

        Collider playerCol = camaraAR.GetComponent<Collider>();
        if (playerCol != null && proyectil.TryGetComponent(out Collider bulletCol))
        {
            Physics.IgnoreCollision(bulletCol, playerCol);
        }

        if (proyectil.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(camaraAR.transform.forward * fuerzaDisparo);
        }

        Destroy(proyectil, 3f);
    }

    public void applyStun(float duration)
    {
        StartCoroutine(Stunned(duration));
    }

    private IEnumerator Stunned(float duracion)
    {
        isStunned = true;
        yield return new WaitForSeconds(duracion);
        isStunned = false;
    }
}