using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering;

[RequireComponent(typeof(SplineContainer)), ExecuteInEditMode]
public class BuildingGenerator : MonoBehaviour
{
    private SplineContainer buildingContainer;
    private float meshDistance;
    private List<Vector3> meshTangents;
    private GameObject childMesh;

    [SerializeField]
    private Mesh wallMesh;
    [SerializeField]
    private Mesh doorMesh;
    [SerializeField]
    private Mesh windowMesh;
    [SerializeField]
    private List<Vector3> meshPoints;

    private void Awake()
    {
        buildingContainer = gameObject.GetComponent<SplineContainer>();
    }

    private void OnValidate()
    {
        if (buildingContainer == null)
        {
            buildingContainer = gameObject.GetComponent<SplineContainer>();
        }

        if (buildingContainer == null) return;
        meshDistance = wallMesh.bounds.size.x;

        CalculatePoints();
    }

    private void CalculatePoints()
    {
        meshPoints = new();
        meshTangents = new();

        Spline spline = buildingContainer.Spline;

        meshPoints.Add(spline.EvaluatePosition(0f));
        meshTangents.Add(spline.EvaluateTangent(0f));

        if (meshDistance <= 0f) return;

        spline.GetPointAtLinearDistance(0f, meshDistance, out float target);

        while (target < 1f)
        {
            meshPoints.Add(spline.EvaluatePosition(target));
            meshTangents.Add(spline.EvaluateTangent(target));

            spline.GetPointAtLinearDistance(target, meshDistance, out target);
        }
    }

    private void GenerateMesh()
    {
        if (childMesh == null)
        {
            childMesh = new GameObject("Mesh", typeof(MeshRenderer), typeof(MeshFilter));
            childMesh.transform.SetParent(transform, false);
        }

        List<CombineInstance> instances = new();
        
        Vector3 position;
        Matrix4x4 offSetMatrix;
        CombineInstance combineInstance;
        Mesh meshInstance = Instantiate(wallMesh);

        for (int mesh = 0; mesh < meshPoints.Count; mesh++)
        {
            Vector3 direction = meshPoints[mesh] - meshPoints[mesh - 1];
            position = meshPoints[mesh];

            Vector3 lookDirection = new Vector3 (-direction.z, direction.y, direction.x);
            offSetMatrix = Matrix4x4.TRS(position, Quaternion.LookRotation(lookDirection), Vector3.one);

            //Separate each piece into a sub-mesh
            for (int subMesh = 0; subMesh < meshInstance.subMeshCount; subMesh++)
            {
                combineInstance = new CombineInstance();
                combineInstance.mesh = meshInstance;
                combineInstance.transform = offSetMatrix;
                combineInstance.subMeshIndex = subMesh;
                instances.Add(combineInstance);
            }
        }

        //instances = CombineBySubMeshIndex(instances, true);
        List<SubMeshDescriptor> subMeshes = InstancesToSubMeshData(instances);

        Mesh finalMesh = new Mesh();
        finalMesh.name = "Wall Mesh";
        finalMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        
        finalMesh.CombineMeshes(instances.ToArray(), false);
        finalMesh.SetSubMeshes(subMeshes.ToArray());

        MeshFilter filter = childMesh.GetComponent<MeshFilter>();
        filter.sharedMesh = finalMesh;
    }

    private List<CombineInstance> CombineBySubMeshIndex(List<CombineInstance> meshes)
    {
        Dictionary<int, List<CombineInstance>> instanceDictionary = new Dictionary<int, List<CombineInstance>>();

        foreach (CombineInstance item in meshes)
        {
            if (instanceDictionary.TryGetValue(item.subMeshIndex, out List<CombineInstance> values))
            {
                values.Add(item);
            }
            else
            {
                instanceDictionary.Add(item.subMeshIndex, new List<CombineInstance>() {item});
            }
        }

        List<CombineInstance> instance = new List<CombineInstance>();

        foreach (var valueSet in instanceDictionary.Values)
        {
            List<CombineInstance> combineInstances = valueSet;
            
            Mesh mesh = new Mesh();

            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(combineInstances.ToArray(), true);

            CombineInstance newInstance = new CombineInstance();
            newInstance.transform = Matrix4x4.identity;
            newInstance.mesh = mesh;
            newInstance.subMeshIndex = combineInstances[0].subMeshIndex;
            instance.Add(newInstance);
        }

        return instance;
    }

    private List<SubMeshDescriptor> InstancesToSubMeshData(List<CombineInstance> instances)
    {
        List<SubMeshDescriptor> descriptors = new List<SubMeshDescriptor>();

        int triangleOffSet = 0;

        foreach (var instance in instances)
        {
            Mesh mesh = instance.mesh;
            Matrix4x4 transform = instance.transform;

            int[] meshTriangles = mesh.GetTriangles(0);
            descriptors.Add(new SubMeshDescriptor(triangleOffSet, meshTriangles.Length));
            triangleOffSet += meshTriangles.Length;
        }

        return descriptors;
    }

    private void OnEnable()
    {
        Spline.Changed += OnSplineChanged;
    }

    private void OnDisable()
    {
        Spline.Changed -= OnSplineChanged;
    }

    private void OnSplineChanged (Spline spline, int value, SplineModification modification)
    {
        if (spline == buildingContainer.Spline && modification == SplineModification.KnotModified)
        {
            CalculatePoints();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (meshPoints == null) return;

        foreach (Vector3 point in meshPoints)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawSphere(point, 0.25f);
        }
    }
}
