using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Map Layout")]
    public MapLayoutSO mapLayout;


    /// <summary>
    /// Listening function, update room
    /// </summary>
    /// <param name="roomVector"></param>
    public void UpdateMapLayoutData(object value)
    {
        var roomVector = (Vector2Int)value;
        var currentRoom = mapLayout.mapRoomDataList.Find(room => room.column == roomVector.x && room.line == roomVector.y);

        currentRoom.roomState = RoomState.Visited;

        // Update the state of all rooms in this column
        var sameColumnRooms = mapLayout.mapRoomDataList.FindAll(room => room.column == roomVector.x);
        foreach (var room in sameColumnRooms)
        {
            if (room.line != roomVector.y)
                room.roomState = RoomState.Locked;
        }

        foreach (var link in currentRoom.linkTo)
        {
            var linkedRoom = mapLayout.mapRoomDataList.Find(r => r.column == link.x && r.line == link.y);
            linkedRoom.roomState = RoomState.Attainable;
        }
    }
}
