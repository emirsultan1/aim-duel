using UnityEngine;
using UnityEngine.UI;

namespace AimDuel.UI
{
    /// <summary>
    /// Customisable crosshair built from plain UI rectangles (no sprite needed).
    /// Put on an empty UI object anchored to the centre of the Canvas.
    /// Change values in the Inspector at runtime and they apply instantly; a settings
    /// menu can call Apply() after changing them.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class Crosshair : MonoBehaviour
    {
        [Header("Lines")]
        public bool showLines = true;
        public Color color = new Color(0f, 1f, 0.6f, 1f);
        [Min(0f)] public float length = 8f;
        [Min(1f)] public float thickness = 2f;
        [Min(0f)] public float gap = 4f;

        [Header("Centre dot")]
        public bool showDot = false;
        [Min(1f)] public float dotSize = 2f;

        [Header("Outline")]
        public bool outline = true;
        public Color outlineColor = Color.black;
        [Min(0f)] public float outlineThickness = 1f;

        private Image top, bottom, left, right, dot;

        private void Awake()
        {
            top = CreatePart("Top");
            bottom = CreatePart("Bottom");
            left = CreatePart("Left");
            right = CreatePart("Right");
            dot = CreatePart("Dot");
            Apply();
        }

        private void OnValidate()
        {
            // Live preview while tweaking values in Play mode.
            if (Application.isPlaying && top != null) Apply();
        }

        public void Apply()
        {
            float offset = gap + length / 2f;

            Layout(top, new Vector2(0f, offset), new Vector2(thickness, length), showLines);
            Layout(bottom, new Vector2(0f, -offset), new Vector2(thickness, length), showLines);
            Layout(left, new Vector2(-offset, 0f), new Vector2(length, thickness), showLines);
            Layout(right, new Vector2(offset, 0f), new Vector2(length, thickness), showLines);
            Layout(dot, Vector2.zero, new Vector2(dotSize, dotSize), showDot);
        }

        private void Layout(Image part, Vector2 position, Vector2 size, bool visible)
        {
            part.gameObject.SetActive(visible && size.x > 0f && size.y > 0f);
            part.color = color;

            RectTransform rt = part.rectTransform;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;

            var partOutline = part.GetComponent<Outline>();
            partOutline.enabled = outline;
            partOutline.effectColor = outlineColor;
            partOutline.effectDistance = new Vector2(outlineThickness, -outlineThickness);
        }

        private Image CreatePart(string partName)
        {
            var go = new GameObject(partName, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            Image image = go.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }
    }
}
