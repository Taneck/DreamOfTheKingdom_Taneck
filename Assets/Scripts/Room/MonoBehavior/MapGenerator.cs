using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public MapConfigSO mapConfig;
    public Room roomPrefab;

    private float screenHeight;
    private float screenWidth;
    private float columnWidth;
    private Vector3 generatePoint;
    public float boarder;

    private List<Room> rooms = new();

    private void Awake()
    {
        screenHeight = Camera.main.orthographicSize * 2f;
        screenWidth = screenHeight * Camera.main.aspect;

        columnWidth = screenWidth / mapConfig.roomBlueprints.Count;
    }

    private void Start()
    {
        CreateMap();
    }

    public void CreateMap()
    {
        var last_amount = 0;
        for (int column = 0; column < mapConfig.roomBlueprints.Count; column++)
        {
            var blueprint = mapConfig.roomBlueprints[column];

            var amount = Random.Range(blueprint.min, blueprint.max);
            while (amount == last_amount)
            {
                amount = Random.Range(blueprint.min, blueprint.max);
            }
            last_amount = amount;

            var startHeight = screenHeight / 2f - screenHeight / (amount + 1);

            generatePoint = new Vector3(-screenWidth / 2f + boarder + columnWidth * column, startHeight, 0f);

            var newPosition = generatePoint;

            var roomGapY = screenHeight / (amount + 1);
            // Generate rooms vertically with equal spacing based on roomGapY
            for (int i = 0; i < amount; i++)
            {
                // If it's the last column(boss room)
                if (column == mapConfig.roomBlueprints.Count - 1)
                {
                    newPosition.x = screenWidth / 2 - boarder * 2;
                }
                else if (column != 0)
                {
                    newPosition.x = generatePoint.x + Random.Range(-boarder/2f, boarder/2f);
                }
                newPosition.y = startHeight - i * roomGapY;
                var room = Instantiate(roomPrefab, newPosition, Quaternion.identity, transform);

                rooms.Add(room);
            }
        }
    }

    [ContextMenu("ReGenerate Room")]
    public void ReGenerateRoom()
    {
        foreach (var room in rooms)
        {
            Destroy(room.gameObject);
        }
        rooms.Clear();
        CreateMap();
    }
}
