using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class MoneyStack : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum Denomination
    {
        One = 1,
        Five = 5,
        Ten = 10,
        Twenty = 20,
        Fifty = 50,
        Hundred = 100,
        Thousand = 1000
    }

    public Denomination denomination = Denomination.Ten;
    public bool smoothDrag = true;
    public float dragFollowSpeed = 2f;
    public bool debugLog = true; // DEBUG

    public int Value => (int)denomination;
    public Vector3 OriginalScale { get; private set; }
    public DropZone CurrentZone { get; internal set; }

    RectTransform rect;
    CanvasGroup group;
    Canvas canvas;

    Transform startParent;
    int startIndex;
    Vector2 startPos;
    Quaternion startRot;

    bool dragging;
    Vector2 target;
    DropZone lastZone;

    void Log(string msg) // DEBUG
    {
        if (debugLog) Debug.Log($"[MoneyStack {name} ${Value}] {msg}", this);
    }

    void ResetZ()
    {
        Vector3 p = rect.anchoredPosition3D;
        p.z = 0f;
        rect.anchoredPosition3D = p;
    }

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        group = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        startParent = rect.parent;
        startIndex = rect.GetSiblingIndex();
        startPos = rect.anchoredPosition;
        startRot = rect.localRotation;
        OriginalScale = rect.localScale;

        Log($"Awake: parent={startParent.name} index={startIndex} pos={startPos} canvas={(canvas ? canvas.name : "NULL")}"); // DEBUG
    }

    public void OnBeginDrag(PointerEventData e)
    {
        dragging = true;

        lastZone = CurrentZone;
        Log($"BeginDrag: lastZone={(lastZone ? lastZone.name : "none")} pos={rect.anchoredPosition}"); // DEBUG

        if (CurrentZone)
        {
            CurrentZone.RemoveStack(this);
            CurrentZone = null;
        }

        Canvas root = canvas ? canvas.rootCanvas : null;
        if (!root) Debug.LogWarning($"[MoneyStack {name}] rootCanvas is NULL, SetParent skipped", this); // DEBUG
        if (root) rect.SetParent(root.transform, true);
        rect.SetAsLastSibling();
        rect.localScale = OriginalScale;
        ResetZ();

        target = rect.anchoredPosition;
        rect.localRotation = Quaternion.identity;
        group.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;

        float scale = canvas ? canvas.scaleFactor : 1f;
        target += e.delta / scale;

        if (!smoothDrag)
        {
            rect.anchoredPosition = target;
            ResetZ();
        }
    }

    void Update()
    {
        if (!dragging || !smoothDrag) return;

        float t = 1f - Mathf.Exp(-dragFollowSpeed * Time.deltaTime);
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, t);
        ResetZ();
    }

    public void OnEndDrag(PointerEventData e)
    {
        dragging = false;
        group.blocksRaycasts = true;

        bool found = DropZone.FindZoneAtScreenPoint(e.position, e.pressEventCamera, out DropZone zone, this);
        Log($"EndDrag: screenPos={e.position} foundZone={found} zone={(zone ? zone.name : "none")} canAccept={(found && zone && zone.CanAccept(this))}"); // DEBUG

        if (found && zone.CanAccept(this))
        {
            Log($"-> placed in {zone.name}"); // DEBUG
            zone.PlaceMoney(this);
            CurrentZone = zone;
            return;
        }

        if (lastZone && lastZone.CanAccept(this))
        {
            Log($"-> returned to lastZone {lastZone.name}"); // DEBUG
            lastZone.PlaceMoney(this);
            CurrentZone = lastZone;
            return;
        }

        Log($"-> reset to start (parent={startParent.name}, pos={startPos})"); // DEBUG
        rect.SetParent(startParent, false);
        rect.SetSiblingIndex(startIndex);
        rect.anchoredPosition = startPos;
        ResetZ();
        rect.localRotation = startRot;
        rect.localScale = OriginalScale;
        CurrentZone = null;
    }
}