using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
public class FurShells : MonoBehaviour
{
    private Material furMaterial;
    [Range(4, 64)] private int shellCount = 24;

    Matrix4x4[] matrices;
    float[] indices;
    MaterialPropertyBlock block;

    public Material FurMaterial { get => furMaterial; set => furMaterial = value; }
    public int ShellCount { get => shellCount; set => shellCount = value; }
    public Matrix4x4[] Matrices { get => matrices; set => matrices = value; }
    public float[] Indices { get => indices; set => indices = value; }
    public MaterialPropertyBlock Block { get => block; set => block = value; }

    void OnEnable()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr) mr.enabled = false;
    }

    void OnDisable()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr) mr.enabled = true;
    }

    void Update()
    {
        var mesh = GetComponent<MeshFilter>().sharedMesh;
        if (mesh == null || FurMaterial == null) return;

        if (Matrices == null || Matrices.Length != ShellCount)
        {
            Matrices = new Matrix4x4[ShellCount];
            Indices = new float[ShellCount];
            for (int i = 0; i < ShellCount; i++) Indices[i] = i;
            Block = new MaterialPropertyBlock();
            Block.SetFloatArray("_ShellIndex", Indices);
        }

        var m = transform.localToWorldMatrix;
        for (int i = 0; i < ShellCount; i++) Matrices[i] = m;

        FurMaterial.enableInstancing = true;
        FurMaterial.SetFloat("_ShellCount", ShellCount);

        Graphics.DrawMeshInstanced(mesh, 0, FurMaterial, Matrices, ShellCount, Block,
            ShadowCastingMode.Off, false, gameObject.layer);
    }
}
