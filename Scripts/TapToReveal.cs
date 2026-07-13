using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TapToReveal : MonoBehaviour
{
    private Camera arCamera;
    public GameObject[] interactableObjects;

    void OnEnable() { EnhancedTouchSupport.Enable(); }
    void OnDisable() { EnhancedTouchSupport.Disable(); }

    void Start() { arCamera = Camera.main; }

    void Update()
    {
        if (Touch.activeTouches.Count == 0) return;
        var touch = Touch.activeTouches[0];
        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) return;

        Debug.Log("TAP REGISTERED at " + touch.screenPosition);

        Ray ray = arCamera.ScreenPointToRay(touch.screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("HIT: " + hit.collider.gameObject.name);
            InfoPanel panel = hit.collider.GetComponentInParent<InfoPanel>();
            if (panel != null)
            {
                panel.Reveal();
                HideOthers(hit.collider.gameObject);
            }
        }
        else { Debug.Log("NO HIT"); }
    }

    void HideOthers(GameObject tapped)
    {
        foreach (GameObject obj in interactableObjects)
        {
            if (obj != null && obj != tapped)
                obj.SetActive(false);
        }
    }

    public void ShowAll()
    {
        foreach (GameObject obj in interactableObjects)
            if (obj != null) obj.SetActive(true);
    }
}