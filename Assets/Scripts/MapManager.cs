
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }
    [SerializeField]
    private Tilemap theMap;

    [SerializeField]
    private GameObject playerPrefab;
    public Tilemap TheMap { get { return theMap; } }

    [SerializeField]
    private AreaExit[] areaExits;
    public AreaExit[] AreaExits { get { return areaExits; } }
    public static MapManager instance;


    void Awake()
    {
        instance = this;
        if (Setting.isNewGame)
            GeneratePlayer();
        else
            player = FindPlayer();

        if (Setting.isWarping)
            MovePlayerToSpawnPoint();

    }
    public Player FindPlayer()
    {
        return FindAnyObjectByType<Player>();
    }
    private void GeneratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Setting.isNewGame = false;
    }
    private void MovePlayerToSpawnPoint()
    {
        int id = Setting.enterPointId;
        player.transform.position = areaExits[id].SpawnPoint.transform.position;
        Setting.isWarping = false;
    }

}
