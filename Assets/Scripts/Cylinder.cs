using System;
using System.Linq;
using UnityEngine;


public class Cylinder : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int height = 10;
    private int radius = 2;
    private int nbMerid = 100;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * 2 + 2];

        Vector3 centerTop = new Vector3(0, this.height / 2, 0);

        for (int i = 0; i < this.nbMerid; i++)
        {

            vertices[i] = centerTop + (Quaternion.Euler(0, (float) 360 * ((float) i /(float) this.nbMerid), 0) * Vector3.forward * this.radius);

            vertices[i + this.nbMerid] = vertices[i] + Vector3.down * this.height;

        }

        vertices[this.nbMerid * 2] = new Vector3(0, -(this.height / 2), 0);
        vertices[this.nbMerid * 2 + 1] = centerTop;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[this.nbMerid * 12];

        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[i * 6] = i;
            tris[i * 6 + 1] = i + this.nbMerid;
            tris[i * 6 + 2] = i + 1;
            tris[i * 6 + 3] = tris[i * 6 + 2];
            tris[i * 6 + 4] = tris[i * 6 + 1];
            tris[i * 6 + 5] = tris[i * 6 + 1] + 1;

        }

        tris[(this.nbMerid - 1) * 6] = this.nbMerid - 1;
        tris[(this.nbMerid - 1) * 6 + 1] = this.nbMerid * 2 - 1;
        tris[(this.nbMerid - 1) * 6 + 2] = 0;
        tris[(this.nbMerid - 1) * 6 + 3] = tris[(this.nbMerid - 1) * 6 + 2];
        tris[(this.nbMerid - 1) * 6 + 4] = tris[(this.nbMerid - 1) * 6 + 1];
        tris[(this.nbMerid - 1) * 6 + 5] = this.nbMerid;

        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[this.nbMerid * 6 + (i * 3)] = i;
            tris[this.nbMerid * 6 + (i * 3) + 1] = i + 1;
            tris[this.nbMerid * 6 + (i * 3) + 2] = this.nbMerid * 2 + 1;

            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3)] = i + this.nbMerid;
            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3) + 1] = this.nbMerid * 2;
            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3) + 2] = i + this.nbMerid + 1;

        }

        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3)] = this.nbMerid - 1;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + 1] = 0;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + 2] = this.nbMerid * 2 + 1;

        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3)] = (this.nbMerid - 1) + this.nbMerid;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3) + 1] = this.nbMerid * 2;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3) + 2] = this.nbMerid;

        return tris;

    }


    private void Start()
    {

        this.Mesh = new Mesh();
        this.Mesh.name = "CylinderMesh";

        this.Mesh.vertices = this.GenerateVerts();
        this.Mesh.triangles = this.GenerateTris();

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();

        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }

}