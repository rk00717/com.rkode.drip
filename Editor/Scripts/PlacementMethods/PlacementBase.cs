using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RKode.DRIP {
public abstract class PlacementBase<T> : IPlacableMethod {
    protected EditorWindow _window;

    protected T _data;
    public T Data => _data;
    object IPlacableMethod.GetData => _data!;

    public bool CanEdit { set; get; }
    public Action<string> OnChangedUndoable { set; get; }

    public PlacementBase(EditorWindow window, T data) {
        _window = window;
        _data = data;
    }

    public abstract List<Vector3> OnCalculatePositions();

    public abstract void OnEditorGUI();
    public abstract void OnSceneGUI(PlacementToolkitEditor window, DebugSetting setting);
}
}