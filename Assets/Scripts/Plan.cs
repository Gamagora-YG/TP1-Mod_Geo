using System;
using UnityEngine;


public class Plan : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int nbLines = 100;
    private int nbCols = 100;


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

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[(this.nbLines *  this.nbCols) * 2 * 3];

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