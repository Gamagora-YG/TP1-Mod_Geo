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

        return new int[]
        {

            //0, 3, 1,
            //0, 2, 3,

            //2, 5, 3,
            //2, 4, 5,

            //4, 1, 5,
            //4, 0, 1

        };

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
