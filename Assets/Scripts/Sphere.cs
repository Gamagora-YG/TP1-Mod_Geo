using System.Drawing;
using UnityEngine;

public class Sphere : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int radius = 2;

    [Range(3, 100)]
    public int nbMerid = 3;
    [Range(2, 100)]
    public int nbParal = 2;


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * this.nbParal + 2];

        Vector3 center = Vector3.zero;
        Vector3 northPole = center + Vector3.up * this.radius;
        Vector3 southPole = center + Vector3.down * this.radius;

        for (int i = 0; i < this.nbMerid; i++)
        {

            for (int j = 1; j <= this.nbParal; j++)
            {

                vertices[i * this.nbParal + j - 1] = center + (Quaternion.Euler(0, (float)360 * ((float)i / (float)this.nbMerid), (float)180 * ((float)j / (float)(this.nbParal + 1))) * Vector3.down * this.radius);
            }

        }

        vertices[this.nbMerid * this.nbParal] = southPole;
        vertices[this.nbMerid * this.nbParal + 1] = northPole;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[6 * this.nbMerid * this.nbParal];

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

        for (int j = 0; j < this.nbParal - 1; j++)
        {

            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 0] = (this.nbMerid - 1) * this.nbParal + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 1] = j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 2] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 3] = (this.nbMerid - 1) * this.nbParal + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 4] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 5] = (this.nbMerid - 1) * this.nbParal + j + 1;

        }

        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 0] = i * this.nbParal;
            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 1] = this.nbMerid * this.nbParal;
            tris[this.nbMerid * 6 * (this.nbParal - 1) + i * 3 + 2] = (i + 1) * this.nbParal;

        }

        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 0] = (this.nbMerid - 1) * this.nbParal;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 1] = this.nbMerid * this.nbParal;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + (this.nbMerid - 1) * 3 + 2] = 0;

        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 0] = i * this.nbParal + (this.nbParal - 1);
            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 1] = (i + 1) * this.nbParal + (this.nbParal - 1);
            tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + i * 3 + 2] = this.nbMerid * this.nbParal + 1;


        }

        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 0] = (this.nbMerid - 1) * this.nbParal + this.nbParal - 1;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 1] = this.nbParal -1;
        tris[this.nbMerid * 6 * (this.nbParal - 1) + this.nbMerid * 3 + (this.nbMerid - 1) * 3 + 2] = this.nbMerid * this.nbParal + 1;

        return tris;

    }


    private void Start()
    {

        this.Mesh = new Mesh();
        this.Mesh.name = "SphereMesh";

        this.Mesh.vertices = this.GenerateVerts();
        this.Mesh.triangles = this.GenerateTris();

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();

        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }

}
