using System;
using System.Linq;
using UnityEngine;


public class Cylinder : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    [Min(1)]
    public int height = 10;
    [Min(1)]
    public int radius = 2;
    [Range(3, 100)]
    public int nbMerid = 10;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * 2 + 2]; // 1 Vertice at the top and 1 at the the bottom, for every meridian. + Each centers, top and bottom.

        Vector3 centerTop = new Vector3(0, this.height / 2, 0);

        for (int i = 0; i < this.nbMerid; i++)
        {

            // We rotate around center top to place a meridian top vertice at equal angles from each other.
            vertices[i] = centerTop + (Quaternion.Euler(0, (float) 360 * ((float) i /(float) this.nbMerid), 0) * Vector3.forward * this.radius);

            // Then we go down from this first vertice to place the bottom one of the actual meridian.
            vertices[i + this.nbMerid] = vertices[i] + Vector3.down * this.height;

        }

        // Adding Bottom and Top Centers at the end of our array. So we always know how to access them easely.
        vertices[this.nbMerid * 2] = new Vector3(0, -(this.height / 2), 0); // Center Bottom
        vertices[this.nbMerid * 2 + 1] = centerTop;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[this.nbMerid * 12]; // 6 Positions per face * nb. of Meridian + 3 for Top Hat * nb. of Meridian * 3 for Top Hat * nb. of Meridian = 12 * nb. of Meridian.

        // Faces between each meridian minus last section. (Cycle back to the first vertices)
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[i * 6] = i;
            tris[i * 6 + 1] = i + this.nbMerid;
            tris[i * 6 + 2] = i + 1;
            tris[i * 6 + 3] = tris[i * 6 + 2];
            tris[i * 6 + 4] = tris[i * 6 + 1];
            tris[i * 6 + 5] = tris[i * 6 + 1] + 1;

        }

        // Last Face.
        tris[(this.nbMerid - 1) * 6] = this.nbMerid - 1;
        tris[(this.nbMerid - 1) * 6 + 1] = this.nbMerid * 2 - 1;
        tris[(this.nbMerid - 1) * 6 + 2] = 0;
        tris[(this.nbMerid - 1) * 6 + 3] = tris[(this.nbMerid - 1) * 6 + 2];
        tris[(this.nbMerid - 1) * 6 + 4] = tris[(this.nbMerid - 1) * 6 + 1];
        tris[(this.nbMerid - 1) * 6 + 5] = this.nbMerid;

        // Hats minus last triangle. (Cycle back to the first vertices)
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            // Top.
            tris[this.nbMerid * 6 + (i * 3)] = i;
            tris[this.nbMerid * 6 + (i * 3) + 1] = i + 1;
            tris[this.nbMerid * 6 + (i * 3) + 2] = this.nbMerid * 2 + 1;

            // Bottom.
            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3)] = i + this.nbMerid;
            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3) + 1] = this.nbMerid * 2;
            tris[this.nbMerid * 6 + (i * 3) + (this.nbMerid * 3) + 2] = i + this.nbMerid + 1;

        }

        // Last Triangle of Top Hat.
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3)] = this.nbMerid - 1;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + 1] = 0;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + 2] = this.nbMerid * 2 + 1;

        // Last Triangle of Bottom Hat.
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3)] = (this.nbMerid - 1) + this.nbMerid;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3) + 1] = this.nbMerid * 2;
        tris[this.nbMerid * 6 + ((this.nbMerid - 1) * 3) + (this.nbMerid * 3) + 2] = this.nbMerid;

        return tris;

    }


    private void Start()
    {

        // Creation of the Mesh Object.
        this.Mesh = new Mesh();
        this.Mesh.name = "CylinderMesh";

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