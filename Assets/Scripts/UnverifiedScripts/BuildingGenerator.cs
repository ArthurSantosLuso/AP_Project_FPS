using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;
using UnityEngine.Rendering;

[RequireComponent(typeof(SplineContainer)), ExecuteInEditMode]
public class BuildingGenerator : MonoBehaviour
{
    private SplineContainer buildingContainer;
    private float meshDistance;
    private Mesh cachedWall, cachedWindow, cachedDoor;
    private Mesh cachedWallSource, cachedWindowSource, cachedDoorSource;

    [SerializeField]
    private Mesh wallMesh;
    [SerializeField]
    private Mesh doorMesh;
    [SerializeField]
    private Mesh windowMesh;

    [SerializeField]
    private List<Vector3> meshPoints;
    private List<Vector3> meshTangents;
    
    [SerializeField]
    private GameObject childMesh;

    [SerializeField]
    private int windowDistribution; //0 = no window; 1 = randomly generate; >1 generate evenly
    [SerializeField]
    private int doorDistribution;
    [SerializeField]
    private int maxDoor;

    [SerializeField, Min(1)]
    private int floorsNumber = 1;

    public List<Vector3> Points => meshPoints;
    public int NumFloors
    {  
        get { return floorsNumber; }
        set { floorsNumber = value; }
    }

    public float Height => wallMesh == null ? 4 : wallMesh.bounds.size.y;

    private void Awake()
    {
        buildingContainer = gameObject.GetComponent<SplineContainer>();
    }
    private void OnEnable()
    {
        Spline.Changed += OnSplineChanged;
    }

    private void OnDisable()
    {
        Spline.Changed -= OnSplineChanged;
    }

    private void OnSplineChanged(Spline spline, int value, SplineModification modification)
    {
        if (buildingContainer == null || wallMesh == null) return;

        if (spline == buildingContainer.Spline)
        {
            meshDistance = wallMesh.bounds.size.x;
            CalculatePoints();
            GenerateMesh();
        }
    }

    public void OnValidate()
    {
        if (buildingContainer == null)
        {
            buildingContainer = gameObject.GetComponent<SplineContainer>();
        }

        if (buildingContainer == null || wallMesh == null) return;

        meshDistance = wallMesh.bounds.size.x;

        CalculatePoints();
        GenerateMesh();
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
        if (meshPoints == null || meshPoints.Count == 0) return;

        if (childMesh == null)
        {
            childMesh = new GameObject("Mesh", typeof(MeshRenderer), typeof(MeshFilter));
            childMesh.transform.SetParent(transform, false);
        }

        MeshFilter filter = childMesh.GetComponent<MeshFilter>();

        if (filter == null)
        {
            filter = childMesh.AddComponent<MeshFilter>();
        }

        if (childMesh.GetComponent<MeshRenderer>() == null)
        {
            childMesh.AddComponent<MeshRenderer>();
        }

        List<CombineInstance> instances = new();
        
        Vector3 position;
        Matrix4x4 offSetMatrix;
        CombineInstance combineInstance;

        Mesh wallInstance = GetInstance(wallMesh, ref cachedWall, ref cachedWallSource); //Instantiate(wallMesh);
        Mesh windowInstance = GetInstance(windowMesh, ref cachedWindow, ref cachedWindowSource);//Instantiate(windowMesh);
        Mesh doorInstance = GetInstance(doorMesh, ref cachedDoor, ref cachedDoorSource); //Instantiate(doorMesh);

        if (windowInstance == null) windowInstance = wallInstance;
        if (doorInstance == null) doorInstance = wallInstance;

        Mesh meshBuilding;

        int doorCount = 0;

        for (int floor = 0; floor < floorsNumber; floor++)
        {
            for (int mesh = 0; mesh < meshPoints.Count; mesh++)
            {
                Vector3 direction;
                Vector3 scale = Vector3.one;

                if (mesh == meshPoints.Count - 1)
                {
                    meshBuilding = wallInstance;
                    float distance = Vector3.Distance(meshPoints[0], meshPoints[meshPoints.Count - 1]);

                    // skip if the gap is too small
                    if (distance < 0.01f) continue;

                    direction = meshPoints[mesh] - meshPoints[0];
                    scale.x = distance / wallInstance.bounds.size.x;
                }
                else
                {
                    direction = meshPoints[mesh] - meshPoints[mesh + 1];

                    if (windowDistribution == 0)
                    {
                        meshBuilding = wallInstance;
                    }
                    else if ((windowDistribution > 1 && mesh % windowDistribution == 0) || (windowDistribution == 1 && UnityEngine.Random.Range(0f, 1f) > 0.5f))
                    {
                        meshBuilding = windowInstance;
                    }
                    else
                    {
                        meshBuilding = wallInstance;
                    }

                    if (floor == 0 && ((doorDistribution > 1 && mesh % doorDistribution == 0) || (doorDistribution == 1 && UnityEngine.Random.Range(0f, 1f) > 0.5f)) && doorCount < maxDoor)
                    {
                        meshBuilding = doorInstance;
                        doorCount++;
                    }
                }

                position = meshPoints[mesh] + new Vector3(0, floor * wallInstance.bounds.size.y) /*- direction.normalized * (wallInstance.bounds.min.x * scale.x)*/;

                Vector3 lookDirection = new Vector3(-direction.z, direction.y, direction.x);
                offSetMatrix = Matrix4x4.TRS(position, Quaternion.LookRotation(lookDirection), scale);

                //Separate each piece into a sub-mesh
                for (int subMesh = 0; subMesh < meshBuilding.subMeshCount; subMesh++)
                {
                    combineInstance = new CombineInstance();
                    combineInstance.mesh = meshBuilding;
                    combineInstance.transform = offSetMatrix;
                    combineInstance.subMeshIndex = subMesh;
                    instances.Add(combineInstance);
                }
            }
        }

        if (instances.Count == 0) return;

        instances = CombineBySubMeshIndex(instances);

        List<SubMeshDescriptor> subMeshes = InstancesToSubMeshData(instances);

        Mesh finalMesh = new Mesh();
        finalMesh.name = "Wall Mesh";
        finalMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        
        finalMesh.CombineMeshes(instances.ToArray(), false);
        finalMesh.SetSubMeshes(subMeshes.ToArray());

        foreach (CombineInstance temporary in instances)
        {
            SafeDestroy(temporary.mesh);
        }
        
        Mesh previous = filter.sharedMesh;
        filter.sharedMesh = finalMesh;

        if (previous != null && previous.name == "Wall Mesh")
        {
            SafeDestroy(previous);
        }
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
            newInstance.subMeshIndex = 0;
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

    private static Mesh GetInstance (Mesh source, ref Mesh cached, ref Mesh cachedSource)
    {
        if (source == null) return null;
        
        if (cached == null || cachedSource != source)
        {
            SafeDestroy(cached);
            cached = Instantiate(source);
            cachedSource = source;
        }

        return cached;
    }

    private static void SafeDestroy (Mesh obj)
    {
        if (obj == null) return;

        if (Application.isPlaying) Destroy(obj);
        else DestroyImmediate(obj);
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
