using UnityEngine;

public class Cone : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private float height = 8.0f;
    private float heightMax = 10.0f;
    private float radiusMax = 2.0f;
    private int nbMerid = 10;

    private float radius
    {
        get
        {

            return this.radiusMax * ((this.heightMax - this.height) / this.heightMax);
        
        }
    }

    private bool isTruncated
    {

        get
        {

            return this.radius > 0;

        }

    }


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * (this.isTruncated ? 2 : 1) + 2];

        Vector3 centerBottom = new Vector3(0, -(this.height / 2), 0);
        Vector3 centerTop = new Vector3(0, this.height / 2, 0) + Vector3.down * (this.heightMax - this.height);

        for (int i = 0; i < this.nbMerid; i++)
        {

            Quaternion angle = Quaternion.Euler(0, (float)360 * ((float)i / (float)this.nbMerid), 0);

            if (this.isTruncated)
            {

                vertices[i] = centerTop + (angle * Vector3.forward * this.radius);

            }

            vertices[i + (this.isTruncated ? this.nbMerid : 0)] = centerBottom + (angle * Vector3.forward * this.radiusMax);

        }

        vertices[this.nbMerid * (this.isTruncated ? 2 : 1)] = centerBottom;
        vertices[this.nbMerid * (this.isTruncated ? 2 : 1) + 1] = centerTop;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[this.nbMerid * (this.isTruncated ? 12 : 6)];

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

        Debug.Log(this.radius);

        this.Mesh.vertices = this.GenerateVerts();
        this.Mesh.triangles = this.GenerateTris();

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();

        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }

}
