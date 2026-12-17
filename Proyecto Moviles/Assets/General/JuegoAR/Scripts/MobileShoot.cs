using UnityEngine;
using System.Collections;

public class MobileShoot : MonoBehaviour
{
    [SerializeField] GameObject prefabMovil;
    [SerializeField] float fuerzaDisparo;
    [SerializeField] Camera camaraAR;
    public bool isStunned = false;

    private void Start()
    {
       camaraAR = Camera.main;
    }

    private void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Shoot();
        }

        else if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (isStunned) return;

        Vector3 bulletInstance = camaraAR.transform.position + camaraAR.transform.forward * 0.15f;
        GameObject proyectil = Instantiate(prefabMovil, bulletInstance, camaraAR.transform.rotation);

        Rigidbody rb = proyectil.GetComponent<Rigidbody>();
        if (rb != null)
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
