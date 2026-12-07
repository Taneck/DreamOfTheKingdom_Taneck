using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BaseEventSO<>))]
public class BaseEventSOEditor<T> : Editor
{
    private BaseEventSO<T> baseEventSO;

    private void OnEnable()
    {
        if (baseEventSO == null)
        {
            baseEventSO = target as BaseEventSO<T>;
        }
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.LabelField("Listeners number: " + GetListners().Count);

        foreach (var listener in GetListners())
        {
            EditorGUILayout.LabelField(listener.ToString()); // Display the name of the listener object
        }
    }

    private List<MonoBehaviour> GetListners()
    {
        List<MonoBehaviour> listeners = new();

        if (baseEventSO == null || baseEventSO.onEventRaised == null)
        {
            return listeners;
        }

        var subscribers = baseEventSO.onEventRaised.GetInvocationList();

        foreach (var subscriber in subscribers)
        {
            var obj = subscriber.Target as MonoBehaviour;
            if (!listeners.Contains(obj) && obj != null)
            {
                listeners.Add(obj);
            }
        }

        return listeners;
    }
}
