using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class UIToolkitSafeArea : MonoBehaviour
{
    [SerializeField] string targetElementName = "App"; // your app-container element name

    Rect lastSafe;
    Vector2Int lastSize;

    void OnEnable() => Apply();
    void Update()
    {
        if (Screen.safeArea != lastSafe || Screen.width != lastSize.x || Screen.height != lastSize.y)
            Apply();
    }

    void Apply()
    {
        lastSafe = Screen.safeArea;
        lastSize = new Vector2Int(Screen.width, Screen.height);

        var root = GetComponent<UIDocument>().rootVisualElement;
        var target = root.Q<VisualElement>(targetElementName);
        if (target == null) return;

        float left = lastSafe.xMin;
        float right = Screen.width - lastSafe.xMax;
        float bottom = lastSafe.yMin;
        float top = Screen.height - lastSafe.yMax;

        // UI Toolkit Y is bottom-up in Screen coords; padding just needs the inset values.
        target.style.paddingLeft = left;
        target.style.paddingRight = right;
        target.style.paddingTop = top;
        target.style.paddingBottom = bottom;
    }
}