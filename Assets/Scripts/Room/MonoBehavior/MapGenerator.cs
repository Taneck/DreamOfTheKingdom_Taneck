using System.Collections.Generic;
using UnityEngine;
using System;
using System.Security.Principal;

public class MapGenerator : MonoBehaviour
{
    [Header("Map Config")]
    public MapConfigSO mapConfig;
    [Header("Map Layout")]
    public MapLayoutSO mapLayout;
    [Header("Prefabs")]
    public Room roomPrefab;
    public LineRenderer linePrefab;

    private float screenHeight;
    private float screenWidth;
    private float columnWidth;
    private Vector3 generatePoint;
    public float boarder;

    private List<Room> rooms = new();
    private List<LineRenderer> lines = new();

    public List<RoomDataSO> roomDataList = new();
    private Dictionary<RoomType, RoomDataSO> roomDataDict = new();

    private void Awake()
    {
        screenHeight = Camera.main.orthographicSize * 2f;
        screenWidth = screenHeight * Camera.main.aspect;

        columnWidth = screenWidth / mapConfig.roomBlueprints.Count;

        foreach (var roomData in roomDataList)
        {
            roomDataDict[roomData.roomType] = roomData;
        }
    }

    // private void Start()
    // {
    //     CreateMap();
    // }

    private void OnEnable()
    {
        if (mapLayout.mapRoomDataList.Count > 0)
        {
            LoadMap();
        }else{
            CreateMap();
        }
    }

    public void CreateMap()
    {
        List<Room> previousColumnRooms = new();

        var last_amount = 0;
        for (int column = 0; column < mapConfig.roomBlueprints.Count; column++)
        {
            var blueprint = mapConfig.roomBlueprints[column];

            var amount = UnityEngine.Random.Range(blueprint.min, blueprint.max);
            while (amount == last_amount)
            {
                amount = UnityEngine.Random.Range(blueprint.min, blueprint.max);
            }
            last_amount = amount;

            var startHeight = screenHeight / 2f - screenHeight / (amount + 1);

            generatePoint = new Vector3(-screenWidth / 2f + boarder + columnWidth * column, startHeight, 0f);

            var newPosition = generatePoint;

            List<Room> currentColumnRooms = new();

            var roomGapY = screenHeight / (amount + 1);
            // Generate rooms vertically with equal spacing based on roomGapY
            for (int i = 0; i < amount; i++)
            {
                // If it's the last column(boss room)
                if (column == mapConfig.roomBlueprints.Count - 1)
                {
                    newPosition.x = screenWidth / 2 - boarder;
                }
                else if (column != 0)
                {
                    newPosition.x = generatePoint.x + UnityEngine.Random.Range(-boarder/2f, boarder/2f);
                }
                newPosition.y = startHeight - i * roomGapY;
                // Create room with a random room type
                var room = Instantiate(roomPrefab, newPosition, Quaternion.identity, transform);
                RoomType newType = GetRandomRoomType(mapConfig.roomBlueprints[column].roomType);

                if (column == 0)
                {
                    room.roomState = RoomState.Attainable;
                }
                else
                {
                    room.roomState = RoomState.Locked;
                }

                room.SetupRoom(column, i, GetRoomData(newType));
                rooms.Add(room);
                currentColumnRooms.Add(room);
            }
            // Connect rooms from the previous column to the current column
            if (previousColumnRooms.Count > 0)
            {
                CreateConnections(previousColumnRooms, currentColumnRooms);
            }
            previousColumnRooms = currentColumnRooms;
        }
    
        SaveMap();
    }

    private void CreateConnections(List<Room> column1, List<Room> column2)
    {
        if (column1.Count == 0 || column2.Count == 0)
        {
            Debug.LogError("Cannot connect empty room columns.", this);
            return;
        }

        // sort the rooms in each column by their y position in descending order
        var sources = new List<Room>(column1);
        var targets = new List<Room>(column2);

        sources.Sort((a, b) =>
            b.transform.position.y.CompareTo(a.transform.position.y));
        targets.Sort((a, b) =>
            b.transform.position.y.CompareTo(a.transform.position.y));

        // if the number of rooms in the next column exceeds twice the number of rooms in the current column
        // must allow more than two connections per room
        int maxConnections = Mathf.Max(
            2,
            Mathf.CeilToInt((float)targets.Count / sources.Count)
        );

        int lastTarget = -1;

        for (int i = 0; i < sources.Count; i++)
        {
            int remainingSources = sources.Count - i - 1;
            var ranges = new List<Vector2Int>();

            int firstStart = Mathf.Max(0, lastTarget);
            int lastStart = Mathf.Min(lastTarget + 1, targets.Count - 1);

            for (int start = firstStart; start <= lastStart; start++)
            {
                int maxEnd = Mathf.Min(
                    start + maxConnections - 1,
                    targets.Count - 1
                );

                for (int end = start; end <= maxEnd; end++)
                {
                    int uncoveredTargets = targets.Count - end - 1;

                    // Ensure that there is enough connection capacity left for the remaining rooms in the next column
                    if (uncoveredTargets <= remainingSources * maxConnections)
                    {
                        ranges.Add(new Vector2Int(start, end));
                    }
                }
            }

            if (ranges.Count == 0)
            {
                Debug.LogError("No valid non-crossing connection range.", this);
                return;
            }

            var range = ranges[UnityEngine.Random.Range(0, ranges.Count)];

            for (int j = range.x; j <= range.y; j++)
            {
                sources[i].linkTo.Add(new Vector2Int(targets[j].column, targets[j].line));

                var line = Instantiate(linePrefab, transform);
                line.SetPosition(0, sources[i].transform.position);
                line.SetPosition(1, targets[j].transform.position);
                lines.Add(line);
            }

            lastTarget = range.y;
        }
    }

    /* Deprecated connection method, replaced by new connection logic

    private void CreateConnections(List<Room> column1, List<Room> column2)
    {
        HashSet<Room> connectedColumn2Rooms = new();

        foreach (var room in column1)
        {
            var target = ConnectToRandomRoom(room, column2, false);
            connectedColumn2Rooms.Add(target);
        }

        foreach (var room in column2)
        {
            if (!connectedColumn2Rooms.Contains(room))
            {
                ConnectToRandomRoom(room, column1, true);
            }
        }
    }

    private Room ConnectToRandomRoom(Room room, List<Room> column2, bool reverse = false)
    {
        Room target;

        target = column2[UnityEngine.Random.Range(0, column2.Count)];

        // Create Line
        var line = Instantiate(linePrefab, transform);
        if (!reverse)
        {
            line.SetPosition(0, room.transform.position);
            line.SetPosition(1, target.transform.position);
        }
        else
        {
            line.SetPosition(0, target.transform.position);
            line.SetPosition(1, room.transform.position);
        }
        lines.Add(line);

        return target;
    }
    */

    [ContextMenu("ReGenerate Room")]
    public void ReGenerateRoom()
    {
        foreach (var room in rooms)
        {
            Destroy(room.gameObject);
        }
        rooms.Clear();
        foreach (var line in lines)
        {
            Destroy(line.gameObject);
        }
        lines.Clear();
        CreateMap();
    }

    private RoomDataSO GetRoomData(RoomType roomType)
    {
        return roomDataDict[roomType];
    }

    private RoomType GetRandomRoomType(RoomType flags)
    {
        string[] options = flags.ToString().Split(",");

        string randomOption = options[UnityEngine.Random.Range(0, options.Length)];

        RoomType roomType = (RoomType)Enum.Parse(typeof(RoomType), randomOption);

        return roomType;
    }

    private void SaveMap()
    {
        mapLayout.mapRoomDataList = new();
        
        // Adding all the rooms to the map layout data list
        for (int i = 0; i < rooms.Count; i++)
        {
            var room = new MapRoomData()
            {
                posX = rooms[i].transform.position.x,
                posY = rooms[i].transform.position.y,
                column = rooms[i].column,
                line = rooms[i].line,
                roomData = rooms[i].roomData,
                roomState = rooms[i].roomState,
                linkTo = rooms[i].linkTo
            };
            mapLayout.mapRoomDataList.Add(room);
        }

        mapLayout.linePositionList = new();
        // Adding all the lines
        for (int i = 0; i < lines.Count; i++)
        {
            var line = new LinePosition()
            {
                startPos = new SerializeVector3(lines[i].GetPosition(0)),
                endPos = new SerializeVector3(lines[i].GetPosition(1))
            };
            mapLayout.linePositionList.Add(line);
        }
    }


    private void LoadMap()
    {
        // Read Room data and create room
        for (int i = 0; i < mapLayout.mapRoomDataList.Count; i++)
        {
            var newPos = new Vector3(mapLayout.mapRoomDataList[i].posX, mapLayout.mapRoomDataList[i].posY, 0);
            var newRoom = Instantiate(roomPrefab, newPos, Quaternion.identity, transform);
            newRoom.roomState = mapLayout.mapRoomDataList[i].roomState;
            newRoom.SetupRoom(mapLayout.mapRoomDataList[i].column, mapLayout.mapRoomDataList[i].line, mapLayout.mapRoomDataList[i].roomData);
            newRoom.linkTo = mapLayout.mapRoomDataList[i].linkTo;
            rooms.Add(newRoom);
        }

        // Read Line data and create lines
        for (int i = 0; i < mapLayout.linePositionList.Count; i++)
        {
            var line = Instantiate(linePrefab, transform);
            line.SetPosition(0, mapLayout.linePositionList[i].startPos.ToVector3());
            line.SetPosition(1, mapLayout.linePositionList[i].endPos.ToVector3());

            lines.Add(line);
        }
    }
}
