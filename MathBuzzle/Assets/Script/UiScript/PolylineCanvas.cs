using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Script
{
    [UxmlElement]
    public partial class PolylineCanvas : VisualElement
    {
        // ---------- Public diagram API ----------
        [Serializable]
        public struct Stroke
        {
            public Vector2[] points; // polyline in math-space
            public Color color;
            public float width;
            public bool closed;
        }

        [Serializable]
        public struct LabelDef
        {
            public Vector2 position;  // math-space
            public string text;
            public Color color;
            public int fontSize;
            public Vector2 pixelOffset; // UI pixel offset
            public bool pulse;          // animate this label
        }

        readonly List<Stroke> _strokes = new();
        readonly List<LabelDef> _labels = new();

        VisualElement _labelsLayer;

        // Fit transform (math-space -> UI)
        public float scale = 20f;
        public Vector2 offset = Vector2.zero;

        // Reveal animation 0..1 (draw partial)
        float _reveal01 = 1f;

        public PolylineCanvas()
        {
            style.flexGrow = 1;
            pickingMode = PickingMode.Ignore;

            _labelsLayer = new VisualElement { name = "labelsLayer" };
            _labelsLayer.style.position = Position.Absolute;
            _labelsLayer.style.left = 0;
            _labelsLayer.style.top = 0;
            _labelsLayer.style.right = 0;
            _labelsLayer.style.bottom = 0;
            _labelsLayer.pickingMode = PickingMode.Ignore;
            hierarchy.Add(_labelsLayer);

            generateVisualContent += OnGenerateVisualContent;

            RegisterCallback<GeometryChangedEvent>(_ => RepositionAllLabels());
        }

        public void ClearAll()
        {
            _strokes.Clear();
            _labels.Clear();
            _labelsLayer.Clear();
            _reveal01 = 1f;
            MarkDirtyRepaint();
        }

        public void SetDiagram(List<Stroke> strokes, List<LabelDef> labels, bool animateReveal)
        {
            _strokes.Clear();
            _labels.Clear();
            _labelsLayer.Clear();

            if (strokes != null) _strokes.AddRange(strokes);
            if (labels != null) _labels.AddRange(labels);

            BuildLabelsUI();

            if (animateReveal) PlayReveal();
            else _reveal01 = 1f;

            MarkDirtyRepaint();
        }

        void BuildLabelsUI()
        {
            for (int i = 0; i < _labels.Count; i++)
            {
                var def = _labels[i];

                var t = new Label(def.text ?? string.Empty);
                t.pickingMode = PickingMode.Ignore;
                t.style.position = Position.Absolute;
                t.style.unityFontStyleAndWeight = FontStyle.Bold;
                t.style.fontSize = Mathf.Max(10, def.fontSize <= 0 ? 16 : def.fontSize);
                t.style.color = new StyleColor(def.color == default ? Color.white : def.color);

                // fade in + small pop
                t.style.opacity = 0f;
                t.style.scale = new Scale(new Vector3(0.95f, 0.95f, 1f));

                _labelsLayer.Add(t);

                PositionLabelElement(t, def);

                t.experimental.animation.Start(0f, 1f, 220, (e, v) => e.style.opacity = v);
                t.experimental.animation.Start(0.95f, 1f, 220, (e, v) =>
                    e.style.scale = new Scale(new Vector3(v, v, 1f)));

                if (def.pulse)
                    PulseLabel(t);
            }
        }

        void RepositionAllLabels()
        {
            if (_labelsLayer == null) return;

            int n = Mathf.Min(_labelsLayer.childCount, _labels.Count);
            for (int i = 0; i < n; i++)
            {
                var ve = _labelsLayer[i];
                PositionLabelElement(ve, _labels[i]);
            }
        }

        void PositionLabelElement(VisualElement ve, LabelDef def)
        {
            Vector2 p = ToUI(def.position) + def.pixelOffset;
            ve.style.left = p.x;
            ve.style.top = p.y;
        }

        void PulseLabel(VisualElement ve)
        {
            void PulseOnce()
            {
                ve.experimental.animation
                    .Start(1f, 1.12f, 180, (e, v) => e.style.scale = new Scale(new Vector3(v, v, 1f)))
                    .onAnimationCompleted = () =>
                    {
                        ve.experimental.animation
                            .Start(1.12f, 1f, 180, (e, v) => e.style.scale = new Scale(new Vector3(v, v, 1f)))
                            .onAnimationCompleted = () =>
                            {
                                ve.schedule.Execute(PulseOnce).ExecuteLater(400);
                            };
                    };
            }

            ve.schedule.Execute(PulseOnce).ExecuteLater(250);
        }

        void PlayReveal()
        {
            _reveal01 = 0f;
            MarkDirtyRepaint();

            const int ms = 550;
            long start = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            schedule.Execute(() =>
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                float t = Mathf.Clamp01((now - start) / (float)ms);

                // EaseOutCubic
                float e = 1f - Mathf.Pow(1f - t, 3f);
                _reveal01 = e;

                MarkDirtyRepaint();
            }).Every(16).Until(() => _reveal01 >= 0.999f);
        }

        // ---------- Rendering ----------
        void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            var p = mgc.painter2D;

            for (int s = 0; s < _strokes.Count; s++)
            {
                var st = _strokes[s];
                if (st.points == null || st.points.Length < 2) continue;

                p.lineWidth = Mathf.Max(1f, st.width);
                p.strokeColor = st.color == default ? Color.cyan : st.color;
                p.lineCap = LineCap.Round;
                p.lineJoin = LineJoin.Round;

                int maxIndex = Mathf.Clamp(
                    Mathf.FloorToInt((st.points.Length - 1) * _reveal01) + 1,
                    2,
                    st.points.Length
                );

                p.BeginPath();
                p.MoveTo(ToUI(st.points[0]));
                for (int i = 1; i < maxIndex; i++)
                    p.LineTo(ToUI(st.points[i]));

                if (st.closed && maxIndex == st.points.Length)
                    p.ClosePath();

                p.Stroke();
            }
        }

        Vector2 ToUI(Vector2 math)
        {
            // invert Y so math +Y goes up on screen
            return new Vector2(math.x * scale, -math.y * scale) + offset;
        }
    }
}
