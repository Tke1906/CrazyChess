using UnityEngine;

public class ChessControl : MonoBehaviour
{

    public GameObject King;
    public GameObject Queen;
    public GameObject[] Rook;
    public GameObject[] Bishop;
    public GameObject[] Knight;
    public GameObject[] Pawn;
    public GameObject TileMap;

    public int CasaX;
    public int CasaY;

    private Vector2 offset;
    

    public static Vector2[,] Map = new Vector2[8, 8];
    public float positionX = -3.5f;
    public float positionY = 3.5f;
    // -3.5 > 3.5 +1

    public void MatrizFormation()
    {
        for (int u = 0; u < Map.GetLength(0); u++)
        {

            for (int i = 0; i < Map.GetLength(1); i++)
            {

                Map[i, u] = new Vector2(positionX, positionY);
                positionX += 1f;

            }
            positionX = -3.5f;
            positionY -= 1f;

        }
    }

    void Start()
    {
        MatrizFormation();
        InitialPosition();
    }

    private Vector2 Position(int x, int y)
    {
        Vector2 tile = TileMap.transform.position;
        tile = Map[x, y];
        return tile;
    }

    void InitialPosition()
    {
        King.transform.position = Position(4, 7);
        Queen.transform.position = Position(3, 7);
    }

    // public Vector2 KingConfig()
    // {
    
    // }
    // Update is called once per frame
    void Update()
    {
        
    }
}
