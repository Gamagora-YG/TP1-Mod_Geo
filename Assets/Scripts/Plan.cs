using System;
using UnityEngine;

public class Plan : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;


    private Vector3[] GenerateVerts()
    {
        
        return new Vector3[]
        {

            new Vector3(1, 0, 0), new Vector3(0, 0, 0), new Vector3(0, 0, 1)

        };

    }
    private int[] GenerateTris()
    {

        return new int[]
        {

            0, 1, 2

        };

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
    // Update is called once per frame
    void Update()
    {
        
    }

}