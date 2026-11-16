using System;
using UnityEngine;

public class Plan : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int nbLines = 3;
    private int nbCols = 3;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[(this.nbLines + 1) * (this.nbCols + 1)];

        for (int i = 0; i < this.nbLines + 1; i++)
        {

            for (int j = 0; j < this.nbCols + 1; j++)
            {

                vertices[i * (this.nbCols + 1) + j] = new Vector3(i, 0, j);

            }

        }

        return vertices;

        // 0:0 - 0 0 0 = 0
        // 0:1 - 0 0 1 = 1
        // 0:2 - 0 0 2 = 2
        // 0:3 - 0 0 3 = 3
        // 1:0 - 1 0 0 = 4
        // 1:1 - 1 0 1 = 5
        // 1:2 - 1 0 2 = 6
        // 1:3 - 1 0 3 = 7
        // 2:0 - 2 0 0 = 8
        // 2:1 - 2 0 1 = 9
        // 2:2 - 2 0 2 = 10
        // 2:3 - 2 0 3 = 11
        // 3:0 - 3 0 0 = 12
        // 3:1 - 3 0 1 = 13
        // 3:2 - 3 0 2 = 14
        // 3:3 - 3 0 3 = 15

    }
    private int[] GenerateTris()
    {

        return new int[]{

            // Line 1
            0, 1, 4,
            5, 4, 1,
            1, 2, 5,
            6, 5, 2,
            2, 3, 6,
            7, 6, 3,

            // Line 2
            4, 5, 8,
            9, 8, 5,
            5, 6, 9,
            10, 9, 6,
            6, 7, 10,
            11, 10, 7,

            //Line 3
            8, 9, 12,
            13, 12, 9,
            9, 10, 13,
            14, 13, 10,
            10, 11, 14,
            15, 14, 11

        };


    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        this.Mesh = new Mesh();
        this.Mesh.name = "PlanMesh";

        this.Mesh.vertices = this.GenerateVerts();
        this.Mesh.triangles = this.GenerateTris();

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();
        
        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }

}