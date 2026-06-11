using UnityEngine;

namespace RKode.DRIP {
    public struct DebugSetting {
        public bool showGizmos;
        public float spawnPositionGizmoSize;
        public bool visualizeHeatMap;
        public bool visualizeHeatPercentage;

        public Color gizmoColor;
        public Gradient heatMapGradient;

        // Bezier Curve Path
        public float bezierPointGizmoSize;
        public Color anchorPointColor;
        public Color controlPointColor;
        public float bezierLineWidth;
        public Color bezierLineColor;
    }
}
