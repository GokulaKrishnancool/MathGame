using System;
using System.Collections.Generic;
using UnityEngine;

namespace Script
{
    // -------------------------------------------------------------------------
    // DATA TYPES
    // -------------------------------------------------------------------------

    public enum DiagramKind
    {
        None = 0,
        Polyline = 1,
        Polygon = 2,
        MultiStroke = 3
    }

    [Serializable]
    public struct DiagramData
    {
        public DiagramKind kind;
        public List<PolylineCanvas.Stroke> strokes;
        public List<PolylineCanvas.LabelDef> labels;

        public static DiagramData None => new DiagramData
        {
            kind = DiagramKind.None,
            strokes = null,
            labels = null
        };
    }

    public enum QuestionDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
        Advanced = 3
    }

    [Serializable]
    public struct MathQuestion
    {
        // Topic
        public string topic;

        // Display
        public string shortTitle; // e.g., "Add two numbers"
        public string kidFriendlyQuestion; // plain language version
        public string story; // small story context (optional)

        // Legacy fields (your current UI code uses these)
        public string questionText;
        public string answer;
        public Vector2[] graphPoints;
        public Vector2[] auxPoints;

        // Diagram output (PolylineCanvas.SetDiagram)
        public bool needsDiagram;
        public string diagramHint;
        public DiagramData diagram;

        // Teaching content
        public QuestionDifficulty difficulty;
        public string[] hints; // short hints, shown one by one
        public string[] steps; // step-by-step solution
        public string finalExplanation; // short final explanation
        public string[] commonMistakes; // optional
    }

    public interface IMathGenerator
    {
        MathQuestion Generate();
    }

   
   
}