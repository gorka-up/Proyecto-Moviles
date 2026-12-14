using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ImageTracker : MonoBehaviour
{
    [Serializable]
    public struct NamedPrefab
    {
        public string ImagenesInvocacion;
        public GameObject prefab;
    }

    [Header("Configuración")]
    [SerializeField] private XRReferenceImageLibrary referenceLibrary;
    [SerializeField] private List<NamedPrefab> prefabsList;
    //[SerializeField] private TextMeshProUGUI statusText;

    private ARTrackedImageManager _trackedImageManager;

    private void Awake()
    {
        _trackedImageManager = GetComponent<ARTrackedImageManager>();

        // Asignamos la librería si no se puso en el Inspector
        if (_trackedImageManager.referenceLibrary == null && referenceLibrary != null)
        {
            _trackedImageManager.referenceLibrary = referenceLibrary;
        }
    }
    private void OnEnable() => _trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    private void OnDisable() => _trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);

    void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        // 1. Cuando se detecta una imagen por primera vez
        foreach (var trackedImage in eventArgs.added)
        {
            SpawnPrefab(trackedImage);
        }

        // 2. Cuando la imagen se mueve o cambia su estado de tracking
        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateVisibility(trackedImage);
        }

        // 3. Cuando el sistema elimina la referencia del marcador
        foreach (var removedPair in eventArgs.removed)
        {
            ARTrackedImage trackedImage = removedPair.Value;
            if (trackedImage.transform.childCount > 0)
            {
                trackedImage.transform.GetChild(0).gameObject.SetActive(false);
            }
            Debug.Log("Marcador perdido");
        }

        void SpawnPrefab(ARTrackedImage trackedImage)
        {
            string imgName = trackedImage.referenceImage.name;

            foreach (var item in prefabsList)
            {     
                // Instanciamos como hijo del ARTrackedImage para heredar posición y rotación
                if (item.ImagenesInvocacion == imgName)
                {

                    GameObject instance = Instantiate(item.prefab, trackedImage.transform);
                    instance.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                    instance.transform.localRotation = Quaternion.identity;
                    Debug.Log($"Detectado: {imgName}");
                    break;
                }
            }
        }

        void UpdateVisibility(ARTrackedImage trackedImage)
        {
            if (trackedImage.transform.childCount > 0)
            {
                // Solo mostramos el objeto si el tracking es fiable 
                bool isTracking = trackedImage.trackingState == TrackingState.Tracking;
                trackedImage.transform.GetChild(0).gameObject.SetActive(isTracking);
                string imgName = trackedImage.referenceImage.name;

                if (isTracking)
                {
                    Debug.Log($"Rastreando: {imgName}");
                }
                else
                {
                    Debug.Log($"Tracking limitado: {imgName}");
                }
            }
        }
    }
}