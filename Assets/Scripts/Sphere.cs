using System.Drawing;
using UnityEngine;

public class Sphere : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    [Min(1)]
    public int radius = 2;

    [Range(3, 100)]
    public int nbMerid = 3;
    [Range(2, 100)]
    public int nbParal = 2;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * this.nbParal + 2]; // Every cross-section of each Meridian with each parallel + both Poles.

        Vector3 center = Vector3.zero; // Center of our Sphere.
        Vector3 northPole = center + Vector3.up * this.radius; // North Pole.
        Vector3 southPole = center + Vector3.down * this.radius; // South Pole.

        for (int i = 0; i < this.nbMerid; i++)
        {

            for (int j = 1; j <= this.nbParal; j++)
            {

                // For every meridian, we start from the South Pole, and go up to the North Pole, adding a vertice at each parallel position. (180° of a Meridian divided nbParal + 1 section) Each Meridian is at an equal angle from each other on Axis Y.
                vertices[i * this.nbParal + j - 1] = center + (Quaternion.Euler(0, (float)360 * ((float)i / (float)this.nbMerid), (float)180 * ((float)j / (float)(this.nbParal + 1))) * Vector3.down * this.radius);
            
            }

        }

        // Adding South and North Pole at the end of our array. So we always know how to access them easely.
        vertices[this.nbMerid * this.nbParal] = southPole;
        vertices[this.nbMerid * this.nbParal + 1] = northPole;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[6 * this.nbMerid * this.nbParal]; // 6 positions for a face, a face for every Meridian * the number of Parralels - 1. Then 3 Positions * the number of Meridians to close off the top. Same thing for the bottom. 

        // Faces all around minus last section. (Cycle back to the first vertices)
        for (int j = 0; j < this.nbParal - 1; j++)
        {

            for (int i = 0; i < this.nbMerid - 1; i++)
            {

                tris[i * 6 + j * this.nbMerid * 6 + 0] = i * this.nbParal + j;
                tris[i * 6 + j * this.nbMerid * 6 + 1] = (i + 1) * this.nbParal + j;
                tris[i * 6 + j * this.nbMerid * 6 + 2] = (i + 1) * this.nbParal + j + 1;
                tris[i * 6 + j * this.nbMerid * 6 + 3] = i * this.nbParal + j;
                tris[i * 6 + j * this.nbMerid * 6 + 4] = (i + 1) * this.nbParal + j + 1;
                tris[i * 6 + j * this.nbMerid * 6 + 5] = i * this.nbParal + j + 1;

            }

        }

        // Last Section of Faces.
        for (int j = 0; j < this.nbParal - 1; j++)
        {

            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 0] = (this.nbMerid - 1) * this.nbParal + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 1] = j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 2] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 3] = (this.nbMerid - 1) * this.nbParal + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 4] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 5] = (this.nbMerid - 1) * this.nbParal + j + 1;

        }

        // Bottom Hat minus last triangle. (Cycle back to the first vertices)
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 0] = i * this.nbParal;
            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 1] = this.nbMerid * this.nbParal;
            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 2] = (i + 1) * this.nbParal;

        }

        // Last Triangle of Bottom Hat.
        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 0] = (this.nbMerid - 1) * this.nbParal;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 1] = this.nbMerid * this.nbParal;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 2] = 0;

        // Top Hat minus last triangle. (Cycle back to the first vertices)
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 0] = i * this.nbParal + (this.nbParal - 1);
            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 1] = (i + 1) * this.nbParal + (this.nbParal - 1);
            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 2] = this.nbMerid * this.nbParal + 1;


        }

        // Last Triangle of Top Hat.
        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 0] = (this.nbMerid - 1) * this.nbParal + this.nbParal - 1;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 1] = this.nbParal -1;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 2] = this.nbMerid * this.nbParal + 1;

        return tris;

    }


    private void Start()
    {

        // Creation of the Mesh Object.
        this.Mesh = new Mesh();
        this.Mesh.name = "SphereMesh";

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
