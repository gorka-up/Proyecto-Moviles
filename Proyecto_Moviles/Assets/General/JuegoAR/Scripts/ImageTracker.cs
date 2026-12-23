using System;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] private TextMeshProUGUI debugText;

    private ARTrackedImageManager _trackedImageManager;

    private void Awake()
    {
        _trackedImageManager = GetComponent<ARTrackedImageManager>();

        if (_trackedImageManager.referenceLibrary == null && referenceLibrary != null)
        {
            _trackedImageManager.referenceLibrary = referenceLibrary;
        }
    }

    private void OnEnable() => _trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    private void OnDisable() => _trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            SpawnPrefab(trackedImage);
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateVisibility(trackedImage);
        }

        foreach (var removedPair in eventArgs.removed)
        {
            ARTrackedImage trackedImage = removedPair.Value;
            if (trackedImage.transform.childCount > 0)
            {
                trackedImage.transform.GetChild(0).gameObject.SetActive(false);
            }
            SetDebug("Marcador perdido");
        }
    }

    private void SpawnPrefab(ARTrackedImage trackedImage)
    {
        if (trackedImage.transform.childCount > 0) return;

        string imgName = trackedImage.referenceImage.name;

        foreach (var item in prefabsList)
        {
            if (item.ImagenesInvocacion == imgName && item.prefab != null)
            {
                GameObject instance = Instantiate(item.prefab, trackedImage.transform);
                instance.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                instance.transform.localRotation = Quaternion.identity;
                SetDebug($"Detectado: {imgName} ({trackedImage.trackingState})");
                break;
            }
        }
    }

    private void UpdateVisibility(ARTrackedImage trackedImage) // Actualiza la visibilidad del prefab asociado al score
    {
        string imgName = trackedImage.referenceImage.name;
        bool isTracking = trackedImage.trackingState == TrackingState.Tracking;

        if (trackedImage.transform.childCount > 0)
        {
            trackedImage.transform.GetChild(0).gameObject.SetActive(isTracking);
        }

        SetDebug($"{imgName}: {trackedImage.trackingState}");
    }

    private void SetDebug(string msg)
    {
        Debug.Log(msg);
        if (debugText != null)
        {
            debugText.text = msg;
        }
    }
}