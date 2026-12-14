using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
//using TMPro;

[RequireComponent(typeof(ARTrackedImageManager))]
public class MultiImageTracker : MonoBehaviour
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
    private readonly Dictionary<string, GameObject> _prefabDictionary = new Dictionary<string, GameObject>();
    private readonly Dictionary<string, GameObject> _spawnedObjects = new Dictionary<string, GameObject>();

    private void Awake()
    {
        _trackedImageManager = GetComponent<ARTrackedImageManager>();

        // Asignamos la librería si no se puso en el Inspector
        if (_trackedImageManager.referenceLibrary == null && referenceLibrary != null)
            _trackedImageManager.referenceLibrary = referenceLibrary;

        // Llenamos el diccionario de prefabs
        foreach (var item in prefabsList)
        {
            if (!_prefabDictionary.ContainsKey(item.ImagenesInvocacion))
                _prefabDictionary.Add(item.ImagenesInvocacion, item.prefab);
        }
    }

    private void OnEnable() => _trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    private void OnDisable() => _trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        // 1. Cuando se detecta una imagen por primera vez
        foreach (var trackedImage in eventArgs.added)
        {
            SpawnOrUpdatePrefab(trackedImage);
        }

        // 2. Cuando la imagen se mueve o cambia su estado de tracking
        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateVisibilityAndPose(trackedImage);
        }

        // 3. Cuando el sistema elimina la referencia del marcador
        foreach (var removedPair in eventArgs.removed)
        {
            ARTrackedImage trackedImage = removedPair.Value; // <-- Aquí está el cambio clave
            string imgName = trackedImage.referenceImage.name;

            if (_spawnedObjects.TryGetValue(imgName, out GameObject obj))
            {
                obj.SetActive(false);
            }
            Debug.Log("Marcador perdido");
        }
    }

    private void SpawnOrUpdatePrefab(ARTrackedImage trackedImage)
    {
        string imgName = trackedImage.referenceImage.name;

        if (_prefabDictionary.TryGetValue(imgName, out GameObject prefabToSpawn))
        {
            // Instanciamos como hijo del ARTrackedImage para heredar posición y rotación
            GameObject instance = Instantiate(prefabToSpawn, trackedImage.transform);

            // Centramos y elevamos ligeramente (+0.01m) para evitar z-fighting con el papel
            instance.transform.localPosition = new Vector3(0f, 0.01f, 0f);
            instance.transform.localRotation = Quaternion.identity;

            _spawnedObjects[imgName] = instance;
            Debug.Log($"Detectado: {imgName}");
        }
    }

    private void UpdateVisibilityAndPose(ARTrackedImage trackedImage)
    {
        string imgName = trackedImage.referenceImage.name;

        if (_spawnedObjects.TryGetValue(imgName, out GameObject instance))
        {
            // Solo mostramos el objeto si el tracking es fiable (TrackingState.Tracking)
            bool isTracking = trackedImage.trackingState == TrackingState.Tracking;
            instance.SetActive(isTracking);

            if (isTracking)
                Debug.Log($"Rastreando: {imgName}");
            else
                Debug.Log($"Tracking limitado: {imgName}");
        }
    }
}