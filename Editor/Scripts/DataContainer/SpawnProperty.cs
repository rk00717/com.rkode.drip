using UnityEngine;

namespace RKode.DRIP {
    [System.Serializable]
    public class SpawnProperty {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 normal;

        public SpawnProperty() {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            normal = Vector3.up;
        }

        public SpawnProperty(Vector3 position) {
            this.position = position;
            rotation = Quaternion.identity;
            normal = Vector3.up;
        }

        public SpawnProperty(Vector3 position, Vector3 normal) {
            this.position = position;
            rotation = Quaternion.identity;
            this.normal = normal;
        }
    }
}