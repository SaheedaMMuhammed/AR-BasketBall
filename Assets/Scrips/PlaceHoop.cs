using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System;
using UnityEngine.SocialPlatforms.Impl;

public class PlaceHoop : MonoBehaviour
{
    public ScoreManager scoreManager;
    //public ScoreManager scoremanager;
    public GameObject WinParticle;
    public Camera arCamera;
    [SerializeField]
    [Tooltip("Instantiate  this prefab on a place at the touch location")]
    GameObject m_HoopPrefab;

    [SerializeField]
    private GameObject BasketBall;

    public GameObject placedPrefab
    {
        get { return m_HoopPrefab; }
        set { m_HoopPrefab = value; }
    }
    public GameObject spawnedHoop { get; private set; }

    public static event Action onPlacedObject;

    private bool isPlaced = false;
    public Vector3 HoopOffset;

    [SerializeField]
    ARRaycastManager m_RaycastManager;

    [SerializeField] private ARPlaneManager planeManager;

    static List<ARRaycastHit> s_hits = new List<ARRaycastHit>();

    private void Awake()
    {
        m_RaycastManager = GetComponentInParent<ARRaycastManager>();
        planeManager = GetComponentInParent<ARPlaneManager>();
    }
    private void Update()
    {
        BasketBall.SetActive(isPlaced);
        if (isPlaced) return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (m_RaycastManager.Raycast(touch.position, s_hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitpose = s_hits[0].pose;



                    spawnedHoop = Instantiate(m_HoopPrefab, hitpose.position + HoopOffset, Quaternion.identity);
                    spawnedHoop.transform.parent = transform.parent;

                    // Calculate direction to camera (flattened so hoop stays upright)
                    Vector3 directionToCamera = arCamera.transform.position - spawnedHoop.transform.position;
                    directionToCamera.y = 0;

                    // Face the camera
                    Quaternion rotationToCamera = Quaternion.LookRotation(directionToCamera);

                    // Apply rotation fix that placement rotation issue
                    Quaternion fixRotation = Quaternion.Euler(0, 90f, 0f); //because my prefab was 90 degree not in position
                    spawnedHoop.transform.rotation = rotationToCamera * fixRotation;




                    isPlaced = true;

                    isPlaced = true;

                    if (planeManager != null)
                    {
                        planeManager.enabled = false;

                        foreach (var plane in planeManager.trackables)
                        {
                            plane.gameObject.SetActive(false);
                        }
                    }


                    if (onPlacedObject != null)
                    {
                        onPlacedObject();
                    }
                }
            }
        }
    }
    public void RemoveHoop()
    {
        
        isPlaced = false;
        Destroy(spawnedHoop);

         scoreManager.score= 0;
        scoreManager.scoreText.text=scoreManager.score.ToString();

        if (planeManager != null)
        {
            planeManager.enabled = true;

            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(true);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            WinParticle.SetActive(true);
            StartCoroutine(StopParticletime());
        }
    }
    IEnumerator StopParticletime()
    {
        WinParticle.SetActive(false);
        yield return new WaitForSeconds(2f);
    }
}

