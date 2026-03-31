using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GazePointer : MonoBehaviour
{
    public float gazeTime = 5f;
    public Image reticleProgress;           // Optional radial fill
    public Transform reticleVisual;         // Assign the reticle image here to scale/highlight

    private float timer = 0f;
    private GameObject currentTarget = null;

    private Vector3 reticleOriginalScale;
    public Vector3 reticleHighlightScale = new Vector3(1.3f, 1.3f, 1.3f); // Scale when gazing
    [SerializeField] private LayerMask interactableLayerMask;

    private PointerEventData pointerData;
    [SerializeField]private EventSystem eventSystem;

    void Start()
    {
        eventSystem = EventSystem.current;

        if (reticleVisual != null)
        {
            RectTransform visualRect = reticleVisual.GetComponent<RectTransform>();
            if (visualRect != null)
            {
                visualRect.sizeDelta *= 1.1f;  // Shrink the size of the hand icon
            }

            reticleOriginalScale = reticleVisual.localScale;
        }

        if (reticleProgress != null && reticleVisual != null)
        {
            RectTransform visualRect = reticleVisual.GetComponent<RectTransform>();
            RectTransform progressRect = reticleProgress.GetComponent<RectTransform>();

            if (visualRect != null && progressRect != null)
            {
                progressRect.sizeDelta = visualRect.sizeDelta;
                progressRect.localScale = visualRect.localScale;
            }
        }
    }

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        // First, try Physics Raycast (for 3D objects like teleport targets)
        bool hit3D = Physics.Raycast(ray, out hit, Mathf.Infinity, interactableLayerMask);

        // Then, check for UI elements under the reticle
        pointerData = new PointerEventData(eventSystem);
        pointerData.position = new Vector2(Screen.width / 2, Screen.height / 2); // Center screen

        var uiHits = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, uiHits);

        GameObject uiTarget = null;

        foreach (var result in uiHits)
        {
            if (result.gameObject.CompareTag("UIButton"))
            {
                uiTarget = result.gameObject;
                break;
            }
        }

        GameObject hitObject = uiTarget != null ? uiTarget : (hit3D ? hit.collider.gameObject : null);

        if (hitObject != null)
        {
            if (hitObject != currentTarget)
            {
                currentTarget = hitObject;
                timer = 0f;
                HighlightReticle(true);
            }

            timer += Time.deltaTime;

            if (reticleProgress != null)
                reticleProgress.fillAmount = timer / gazeTime;

            if (timer >= gazeTime)
            {
                HandleGazeAction(currentTarget);
                timer = 0f;
            }
        }
        else
        {
            ResetGaze();
        }
    }

    void HandleGazeAction(GameObject target)
    {
        if (target.CompareTag("UIButton"))
        {
            Button btn = target.GetComponent<Button>();
            if (btn != null)
            {
                Debug.Log("Gazed at Button: " + target.name);
                ExecuteEvents.Execute(btn.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
                return;
            }
        }

        if (target.CompareTag("TeleportTarget"))
        {
            Debug.Log("Teleporting to: " + target.name);
            TeleportTo(target.transform.position);
        }
    }

    void TeleportTo(Vector3 targetPosition)
    {
        Transform player = Camera.main.transform.parent;
        if (player != null)
        {
            Vector3 heightOffset = new Vector3(0, -Camera.main.transform.localPosition.y, 0);
            player.position = targetPosition + heightOffset;
        }
        else
        {
            Debug.LogWarning("Player (camera parent) not found!");
        }
    }

    void ResetGaze()
    {
        currentTarget = null;
        timer = 0f;

        if (reticleProgress != null)
            reticleProgress.fillAmount = 0f;

        HighlightReticle(false);
    }

    void HighlightReticle(bool isGazing)
    {
        Vector3 targetScale = isGazing ? reticleHighlightScale : reticleOriginalScale;

        if (reticleVisual != null)
            reticleVisual.localScale = targetScale;

        if (reticleProgress != null)
            reticleProgress.rectTransform.localScale = targetScale;
    }
}