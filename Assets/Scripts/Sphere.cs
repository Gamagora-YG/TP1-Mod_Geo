using System.Drawing;
using UnityEngine;

public class Sphere : MonoBehaviour
{

    public GameObject point;

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int radius = 2;
    private int nbMerid = 4;
    private int nbParal = 4;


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

                Instantiate(this.point, vertices[i * this.nbParal + j - 1], Quaternion.Euler(0, 0, 0));
            }

        }

        vertices[this.nbMerid * this.nbParal] = southPole;
        vertices[this.nbMerid * this.nbParal + 1] = northPole;

        Instantiate(this.point, vertices[this.nbMerid * this.nbParal], Quaternion.Euler(0, 0, 0));
        Instantiate(this.point, vertices[this.nbMerid * this.nbParal + 1], Quaternion.Euler(0, 0, 0));


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[6 * this.nbMerid * (this.nbParal - 1)];

        for (int j = 0; j < this.nbParal - 1; j++)
        {

            for (int i = 0; i < this.nbMerid - 1; i++)
            {

                tris[i * 6 + j * this.nbMerid * 6 + 0] = i + (j * this.nbMerid);
                tris[i * 6 + j * this.nbMerid * 6 + 1] = i + (j * this.nbMerid) + 1 + this.nbMerid;
                tris[i * 6 + j * this.nbMerid * 6 + 2] = i + (j * this.nbMerid) + 1;
                tris[i * 6 + j * this.nbMerid * 6 + 3] = i + (j * this.nbMerid);
                tris[i * 6 + j * this.nbMerid * 6 + 4] = i + (j * this.nbMerid) + this.nbMerid;
                tris[i * 6 + j * this.nbMerid * 6 + 5] = i + (j * this.nbMerid) + 1 + this.nbMerid;

            }

        }

        for (int j = 0; j < this.nbParal - 1; j++)
        {

            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 0] = this.nbMerid * (this.nbParal - 1) + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 1] = j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 2] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 3] = this.nbMerid * (this.nbParal - 1) + j;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 4] = j + 1;
            tris[(this.nbMerid - 1) * 6 + (j * this.nbMerid * 6) + 5] = this.nbMerid * (this.nbParal - 1) + j + 1;

        }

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
