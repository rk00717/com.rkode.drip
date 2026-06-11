using System;
using System.Collections.Generic;
using UnityEngine;

namespace RKode.DRIP {
public interface IPlacableMethod {
    public object GetData { get; }
    public bool CanEdit { set; get; }

    public Action<string> OnChangedUndoable { get; set; }

    public List<Vector3> OnCalculatePositions();

    public void OnEditorGUI();
    public void OnSceneGUI(PlacementToolkitEditor window, DebugSetting setting);
}
}