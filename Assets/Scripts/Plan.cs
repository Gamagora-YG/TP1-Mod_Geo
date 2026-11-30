using System;
using UnityEngine;


public class Plan : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    [Range(1, 100)]
    public int nbLines = 10;
    [Range(1, 100)]
    public int nbCols = 10;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[(this.nbLines + 1) * (this.nbCols + 1)]; // +1 So we have the closing vertices on each sides.

        for (int i = 0; i < this.nbLines + 1; i++)
        {

            for (int j = 0; j < this.nbCols + 1; j++)
            {

                vertices[i * (this.nbCols + 1) + j] = new Vector3(i, 0, j);

            }

        }

        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[(this.nbLines *  this.nbCols) * 6]; // 6 Positions for a face, 1 Face per line per collumn.


        // Plan.
        for (int i = 0; i < this.nbLines; i++)
        {

            for (int j = 0; j < this.nbCols; j++)
            {

                tris[i * (this.nbCols * 6) + (j * 6)] = (i * (this.nbCols + 1)) + j;
                tris[i * (this.nbCols * 6) + (j * 6) + 1] = (i * (this.nbCols + 1)) + j + 1;
                tris[i * (this.nbCols * 6) + (j * 6) + 2] = (i * (this.nbCols + 1)) + j + (this.nbCols + 1);
                tris[i * (this.nbCols * 6) + (j * 6) + 3] = (i * (this.nbCols + 1)) + j + (this.nbCols + 2);
                tris[i * (this.nbCols * 6) + (j * 6) + 4] = (i * (this.nbCols + 1)) + j + (this.nbCols + 1);
                tris[i * (this.nbCols * 6) + (j * 6) + 5] = (i * (this.nbCols + 1)) + j + 1;

            }

        }

        return tris;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        // Creation of the Mesh Object.
        this.Mesh = new Mesh();
        this.Mesh.name = "PlanMesh";

        // Generation of the Mesh.
        this.Mesh.vertices = this.GenerateVerts(); // Generate Vertices.
        this.Mesh.triangles = this.GenerateTris(); // Array of vertices positions, organized in a way every 3 int, is a triangle from those 3 positions in the vertices array.

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();

        // Adding Mesh.
        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }

}