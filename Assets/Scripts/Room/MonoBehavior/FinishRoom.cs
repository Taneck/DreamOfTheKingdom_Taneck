using UnityEngine;

public class FinishRoom : MonoBehaviour
{
    public ObjectEventSO loadMapEvent;
    private void OnMouseDown()
    {
        // Back to map
        loadMapEvent.RaiseEvent(null, this);
        
    }
}
