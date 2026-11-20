using UnityEngine;

public static class ProceduralMeshHelper
{
    /// <summary>
    /// Creates a faceted pine foliage tier with an flared downward skirt and needle-like facets.
    /// </summary>
    public static Mesh CreatePineTierMesh(float bottomRadius, float topRadius, float height, int segments, float skirtDrop = 0.25f)
    {
        Mesh mesh = new Mesh { name = "PineTierMesh" };
        segments = Mathf.Max(6, segments);

        int totalVertices = segments * 6 + segments * 3;
        Vector3[] vertices = new Vector3[totalVertices];
        Vector3[] normals = new Vector3[totalVertices];
        Vector2[] uvs = new Vector2[totalVertices];
        int[] triangles = new int[totalVertices];

        int vIndex = 0;
        int tIndex = 0;
        float angleStep = (2f * Mathf.PI) / segments;

        // Sides with slight star-flair for jagged pine needles
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * angleStep;
            float a1 = (i + 1) * angleStep;

            // Needle branch modulation
            float flair0 = (i % 2 == 0) ? 1.08f : 0.94f;
            float flair1 = ((i + 1) % 2 == 0) ? 1.08f : 0.94f;

            Vector3 b0 = new Vector3(Mathf.Cos(a0) * bottomRadius * flair0, -skirtDrop, Mathf.Sin(a0) * bottomRadius * flair0);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * bottomRadius * flair1, -skirtDrop, Mathf.Sin(a1) * bottomRadius * flair1);
            Vector3 t0 = new Vector3(Mathf.Cos(a0) * topRadius, height, Mathf.Sin(a0) * topRadius);
            Vector3 t1 = new Vector3(Mathf.Cos(a1) * topRadius, height, Mathf.Sin(a1) * topRadius);

            Vector3 n1 = Vector3.Cross(t0 - b0, b1 - b0).normalized;
            Vector3 n2 = Vector3.Cross(t1 - t0, b1 - t0).normalized;

            // Triangle 1
            vertices[vIndex] = b0; normals[vIndex] = n1; uvs[vIndex] = new Vector2(0f, 0f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = t0; normals[vIndex] = n1; uvs[vIndex] = new Vector2(0f, 1f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b1; normals[vIndex] = n1; uvs[vIndex] = new Vector2(1f, 0f); triangles[tIndex++] = vIndex++;

            // Triangle 2
            vertices[vIndex] = t0; normals[vIndex] = n2; uvs[vIndex] = new Vector2(0f, 1f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = t1; normals[vIndex] = n2; uvs[vIndex] = new Vector2(1f, 1f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b1; normals[vIndex] = n2; uvs[vIndex] = new Vector2(1f, 0f); triangles[tIndex++] = vIndex++;
        }

        // Inward bottom cone skirt
        Vector3 bottomApex = new Vector3(0f, height * 0.15f, 0f);
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * angleStep;
            float a1 = (i + 1) * angleStep;
            float flair0 = (i % 2 == 0) ? 1.08f : 0.94f;
            float flair1 = ((i + 1) % 2 == 0) ? 1.08f : 0.94f;

            Vector3 b0 = new Vector3(Mathf.Cos(a0) * bottomRadius * flair0, -skirtDrop, Mathf.Sin(a0) * bottomRadius * flair0);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * bottomRadius * flair1, -skirtDrop, Mathf.Sin(a1) * bottomRadius * flair1);

            vertices[vIndex] = bottomApex; normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(0.5f, 0.5f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b1;        normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(1f, 0f);    triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b0;        normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(0f, 0f);    triangles[tIndex++] = vIndex++;
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>
    /// Creates a faceted alpine mountain peak mesh with jagged ridges.
    /// </summary>
    public static Mesh CreateMountainMesh(float width, float depth, float height, int segments)
    {
        Mesh mesh = new Mesh { name = "LowPolyMountain" };
        segments = Mathf.Max(5, segments);

        Vector3 peak = new Vector3(0f, height, 0f);
        float angleStep = (2f * Mathf.PI) / segments;

        int totalVertices = segments * 3 + segments * 3;
        Vector3[] vertices = new Vector3[totalVertices];
        Vector3[] normals = new Vector3[totalVertices];
        Vector2[] uvs = new Vector2[totalVertices];
        int[] triangles = new int[totalVertices];

        int vIndex = 0;
        int tIndex = 0;

        for (int i = 0; i < segments; i++)
        {
            float a0 = i * angleStep;
            float a1 = (i + 1) * angleStep;

            float r0 = 1.0f + 0.18f * Mathf.Sin(i * 2.7f);
            float r1 = 1.0f + 0.18f * Mathf.Sin((i + 1) * 2.7f);

            Vector3 b0 = new Vector3(Mathf.Cos(a0) * (width * 0.5f) * r0, 0f, Mathf.Sin(a0) * (depth * 0.5f) * r0);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * (width * 0.5f) * r1, 0f, Mathf.Sin(a1) * (depth * 0.5f) * r1);

            Vector3 faceNormal = Vector3.Cross(peak - b0, b1 - b0).normalized;

            vertices[vIndex] = b0;   normals[vIndex] = faceNormal; uvs[vIndex] = new Vector2(0f, 0f);   triangles[tIndex++] = vIndex++;
            vertices[vIndex] = peak; normals[vIndex] = faceNormal; uvs[vIndex] = new Vector2(0.5f, 1f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b1;   normals[vIndex] = faceNormal; uvs[vIndex] = new Vector2(1f, 0f);   triangles[tIndex++] = vIndex++;
        }

        // Bottom Cap
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * angleStep;
            float a1 = (i + 1) * angleStep;
            float r0 = 1.0f + 0.18f * Mathf.Sin(i * 2.7f);
            float r1 = 1.0f + 0.18f * Mathf.Sin((i + 1) * 2.7f);
            Vector3 b0 = new Vector3(Mathf.Cos(a0) * (width * 0.5f) * r0, 0f, Mathf.Sin(a0) * (depth * 0.5f) * r0);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * (width * 0.5f) * r1, 0f, Mathf.Sin(a1) * (depth * 0.5f) * r1);

            vertices[vIndex] = Vector3.zero; normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(0.5f, 0.5f); triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b1;           normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(0f, 0f);     triangles[tIndex++] = vIndex++;
            vertices[vIndex] = b0;           normals[vIndex] = Vector3.down; uvs[vIndex] = new Vector2(1f, 0f);     triangles[tIndex++] = vIndex++;
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
