using System;
using UnityEngine;


public class Cylinder : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int height = 2;
    private int radius = 1;
    private int nbMerid = 3;

    private Vector3 centerTop;
    private Vector3 centerBottom;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid];

        for (int i = 0; i < this.nbMerid; i++)
        {

            vertices[i] = this.centerTop + (Quaternion.Euler(0, (float) 360 * ((float) i /(float) this.nbMerid), 0) * Vector3.forward * this.radius);
            
        }

        return vertices;

    }
    private int[] GenerateTris()
    {

        return new int[]
        {
            
            0, 1, 2

        };

    }


    private void Start()
    {

        this.centerTop = new Vector3(0, this.height / 2, 0);
        this.centerBottom = new Vector3(0, -(this.height / 2), 0);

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