using Unity.VisualScripting;
using UnityEngine;

public class Cone : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    [Min(0.1f)]
    public float height = 10.0f;
    [Min(0.1f)]
    public float heightMax = 10.0f;
    [Min(0.1f)]
    public float radiusMax = 2.0f;

    [Range(3, 100)]
    public int nbMerid = 10;

    private float radius
    {
        get
        {

            return this.radiusMax * ((this.heightMax - this.height) / this.heightMax); // We calculate the radius of top hat according of the percentage the selected height represents from the Max Height.
        
        }
    }

    private bool isTruncated // If the Cone isn't truncated, a face is a triangle, so 3 positions. 6 otherwise.
    {

        get
        {

            return this.radius > 0;

        }

    }


    private Vector3[] GenerateVerts()
    {

        Vector3[] vertices = new Vector3[this.nbMerid * (this.isTruncated ? 2 : 1) + 2]; // If truncated, same as cylinder. It it isn't, we need half the vertices. Only the summit (Center Top) and those of bottom part.

        Vector3 centerBottom = new Vector3(0, -(this.heightMax / 2), 0);
        Vector3 centerTop = new Vector3(0, this.heightMax / 2, 0) + Vector3.down * (this.heightMax - this.height); // Located at the difference between Max Height and Height, starting from the summit.

        for (int i = 0; i < this.nbMerid; i++)
        {

            // Equal Angle on the Y Axis between each Meridian.
            Quaternion angle = Quaternion.Euler(0, (float)360 * ((float)i / (float)this.nbMerid), 0);

            // If truncated, we create top vertices.
            if (this.isTruncated)
            {

                vertices[i] = centerTop + (angle * Vector3.forward * this.radius);

            }

            // Either case, we create bottom vertices.
            vertices[i + (this.isTruncated ? this.nbMerid : 0)] = centerBottom + (angle * Vector3.forward * this.radiusMax);

        }

        // Adding Bottom and Top Centers at the end of our array. So we always know how to access them easely.
        vertices[this.nbMerid * (this.isTruncated ? 2 : 1)] = centerBottom;
        vertices[this.nbMerid * (this.isTruncated ? 2 : 1) + 1] = centerTop;


        return vertices;

    }
    private int[] GenerateTris()
    {

        int[] tris = new int[this.nbMerid * (this.isTruncated ? 12 : 6)]; // If truncated, same as cylinder. If it isn't, we need half the triangles. Cause triangles on the side, not faces and no Top Hat.

        int trisForFace = this.isTruncated ? 6 : 3;

        // Faces/Triangles between each meridian minus last section. (Cycle back to the first vertices)
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            tris[i * trisForFace] = i + (this.isTruncated ? 0 : 1);
            tris[i * trisForFace + 1] = (this.isTruncated ? i : 0) + this.nbMerid + (this.isTruncated ? 0 : 1);
            tris[i * trisForFace + 2] = i + (this.isTruncated ? 1 : 0);

            // If Truncated. Sides are faces, so we need another triangle for each face.
            if (this.isTruncated)
            {

                tris[i * trisForFace + 3] = tris[i * trisForFace + 2];
                tris[i * trisForFace + 4] = tris[i * trisForFace + 1];
                tris[i * trisForFace + 5] = tris[i * trisForFace + 1] + 1;

            }

        }

        // Last Face/Triangle.
        tris[(this.nbMerid - 1) * trisForFace] = this.isTruncated ? this.nbMerid - 1 : 0;
        tris[(this.nbMerid - 1) * trisForFace + 1] = this.nbMerid * (this.isTruncated ? 2 : 1) + (this.isTruncated ? -1 : 1);
        tris[(this.nbMerid - 1) * trisForFace + 2] = this.isTruncated ? 0 : this.nbMerid - 1;

        // Same logic as before
        if (this.isTruncated)
        {

            tris[(this.nbMerid - 1) * trisForFace + 3] = tris[(this.nbMerid - 1) * trisForFace + 2];
            tris[(this.nbMerid - 1) * trisForFace + 4] = tris[(this.nbMerid - 1) * trisForFace + 1];
            tris[(this.nbMerid - 1) * trisForFace + 5] = this.nbMerid;

        }

        // Hats.
        for (int i = 0; i < this.nbMerid - 1; i++)
        {

            // Top Hat only if Truncated minus last triangle. (Cycle back to the first vertices)
            if (this.isTruncated)
            {

                tris[this.nbMerid * trisForFace + (i * 3)] = i;
                tris[this.nbMerid * trisForFace + (i * 3) + 1] = i + 1;
                tris[this.nbMerid * trisForFace + (i * 3) + 2] = this.nbMerid * 2 + 1;

            }

            // Bottom Hat minus last triangle. (Cycle back to the first vertices)
            tris[this.nbMerid * trisForFace + (i * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0)] = i + (this.isTruncated ? this.nbMerid : 0);
            tris[this.nbMerid * trisForFace + (i * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0) + 1] = this.nbMerid * (this.isTruncated ? 2 : 1);
            tris[this.nbMerid * trisForFace + (i * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0) + 2] = i + (this.isTruncated ? this.nbMerid : 0) + 1;

        }

        // Top Hat Last Triangle, only if Truncated.
        if (this.isTruncated)
        {

            tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3)] = this.nbMerid - 1;
            tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3) + 1] = 0;
            tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3) + 2] = this.nbMerid * 2 + 1;

        }

        // Bottom Hat Last Triangle.
        tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0)] = (this.nbMerid - 1) + (this.isTruncated ? this.nbMerid : 0);
        tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0) + 1] = this.nbMerid * (this.isTruncated ? 2 : 1);
        tris[this.nbMerid * trisForFace + ((this.nbMerid - 1) * 3) + (this.isTruncated ? (this.nbMerid * 3) : 0) + 2] = this.isTruncated ? this.nbMerid : 0;

        return tris;

    }


    private void Start()
    {

        // Error case.
        if (this.height > this.heightMax)
        {

            this.height = this.heightMax;
            
        }

        // Creation of the Mesh Object.
        this.Mesh = new Mesh();
        this.Mesh.name = "ConeMesh";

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
