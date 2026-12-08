using UnityEngine;
using UnityEngine.Tilemaps;
public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }


    [SerializeField]
    private Tilemap theMap;
    public Tilemap TheMap { get { return theMap; } }

    public static MapManager instance;

    private void Awake()
    {
        instance = this; 
    }
}







    

