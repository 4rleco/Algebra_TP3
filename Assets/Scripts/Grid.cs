using UnityEngine;

public class Grid : MonoBehaviour
{
    [Header("Grid dot representation")]
    [SerializeField] private GameObject sphere;

    [Header("Grid parameters")]
    [SerializeField] private int size;
    [SerializeField] private int spacing;

    private GameObject[,,] grid;

    private void Awake()
    {
        grid = new GameObject[(int)size, (int)size, (int)size];

        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                for (int k = 0; k < size; k++)
                {
                    grid[i, j, k] = Instantiate(sphere, new Vector3(i + (spacing * i), j + (spacing * j), k + (spacing * k)), Quaternion.identity, gameObject.transform);
                    grid[i, j, k].isStatic = true;
                }
    }

    public GameObject[,,] GetGrid()
    {
        return grid;
    }

    public int GetSize()
    {
        return size;
    }
}
