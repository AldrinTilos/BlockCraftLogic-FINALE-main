using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public GameObject dirtPrefab;
    public GameObject stonePrefab;
    public GameObject bedrockPrefab;
    public GameObject treePrefab;

    public int chunkSize = 32;

    // Fixed terrain height
    public int flatHeight = 5;

    public float treeSpawnChance = 0.05f;

    private void Start()
    {
        GenerateTerrain();
    }

    void GenerateTerrain()
    {
        int halfChunkSize = chunkSize / 2;

        for (int x = -halfChunkSize; x < halfChunkSize; x++)
        {
            for (int z = -halfChunkSize; z < halfChunkSize; z++)
            {
                // Flat terrain height
                int totalHeight = flatHeight;

                for (int y = 0; y <= totalHeight; y++)
                {
                    GameObject newBlock;

                    // Bottom layer = bedrock
                    if (y == 0)
                    {
                        newBlock = Instantiate(
                            bedrockPrefab,
                            new Vector3(x, y, z),
                            Quaternion.identity
                        );
                    }
                    // Top layer = dirt/grass
                    else if (y == totalHeight)
                    {
                        newBlock = Instantiate(
                            dirtPrefab,
                            new Vector3(x, y, z),
                            Quaternion.identity
                        );

                        // Spawn trees on top
                        if (UnityEngine.Random.value < treeSpawnChance)
                        {
                            GameObject newTree = Instantiate(
                                treePrefab,
                                new Vector3(x, y + 1, z),
                                Quaternion.identity
                            );

                            newTree.transform.parent = transform;
                        }
                    }
                    // Middle layers = stone
                    else
                    {
                        newBlock = Instantiate(
                            stonePrefab,
                            new Vector3(x, y, z),
                            Quaternion.identity
                        );
                    }

                    newBlock.transform.parent = transform;
                }
            }
        }
    }
}