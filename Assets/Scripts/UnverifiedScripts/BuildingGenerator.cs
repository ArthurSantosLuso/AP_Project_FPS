using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;
using UnityEngine.Rendering;

[RequireComponent(typeof(SplineContainer)), ExecuteInEditMode]
public class BuildingGenerator : MonoBehaviour
{
    private SplineContainer _buildingContainer;
    private float _meshDistance;
    private Mesh _cachedWall, _cachedWindow, _cachedDoor;
    private Mesh _cachedWallSource, _cachedWindowSource, _cachedDoorSource;
    private Mesh _cachedRoof, _cachedRoofEdge;
    private Mesh _cachedRoofSource, _cachedRoofEdgeSource;

    [SerializeField] private Mesh wallMesh;
    [SerializeField] private Mesh doorMesh;
    [SerializeField] private Mesh windowMesh;
    [SerializeField] private Mesh roofMesh;
    [SerializeField] private Mesh roofEdgeMesh;

    [SerializeField]
    private List<Vector3> meshPoints;
    private List<Vector3> meshTangents;
    
    [SerializeField] private GameObject childMesh;

    [SerializeField] private int windowDistribution; //0 = no windows; 1 = randomly generate; >1 generate evenly
    [SerializeField] private int doorDistribution;
    [SerializeField] private int maxDoor;

    [SerializeField, Min(1)] private int floorsNumber = 1;

    public List<Vector3> Points => meshPoints;

    public int NumFloors
    {  
        get { return floorsNumber; }
        set { floorsNumber = value; }
    }

    public float Height => wallMesh == null ? 4 : wallMesh.bounds.size.y;

    private void Awake()
    {
        _buildingContainer = gameObject.GetComponent<SplineContainer>();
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
        if (_buildingContainer == null || wallMesh == null) return;

        if (spline == _buildingContainer.Spline)
        {
            _meshDistance = wallMesh.bounds.size.x;
            CalculatePoints();
            GenerateMesh();
        }
    }

    public void OnValidate()
    {
        if (_buildingContainer == null)
        {
            _buildingContainer = gameObject.GetComponent<SplineContainer>();
        }

        if (_buildingContainer == null || wallMesh == null) return;

        _meshDistance = wallMesh.bounds.size.x;

        CalculatePoints();
        GenerateMesh();
    }

    private void CalculatePoints()
    {
        meshPoints = new();
        meshTangents = new();

        Spline spline = _buildingContainer.Spline;

        meshPoints.Add(spline.EvaluatePosition(0f));
        meshTangents.Add(spline.EvaluateTangent(0f));

        if (_meshDistance <= 0f) return;

        spline.GetPointAtLinearDistance(0f, _meshDistance, out float target);

        while (target < 1f)
        {
            meshPoints.Add(spline.EvaluatePosition(target));
            meshTangents.Add(spline.EvaluateTangent(target));

            spline.GetPointAtLinearDistance(target, _meshDistance, out target);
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

        Mesh wallInstance = GetInstance(wallMesh, ref _cachedWall, ref _cachedWallSource);
        Mesh windowInstance = GetInstance(windowMesh, ref _cachedWindow, ref _cachedWindowSource); 
        Mesh doorInstance = GetInstance(doorMesh, ref _cachedDoor, ref _cachedDoorSource); 

        if (windowInstance == null) windowInstance = wallInstance;
        if (doorInstance == null) doorInstance = wallInstance;

        Mesh roofInstance = GetInstance(roofMesh, ref _cachedRoof, ref _cachedRoofSource);
        Mesh roofEdgeInstance = GetInstance(roofEdgeMesh, ref _cachedRoofEdge, ref _cachedRoofEdgeSource);

        int rowCount = roofEdgeInstance != null ? floorsNumber + 1 : floorsNumber;

        Mesh meshBuilding;

        int doorCount = 0;

        for (int floor = 0; floor < rowCount; floor++)
        {
            bool isRoofEdgeRow = floor == floorsNumber;

            for (int mesh = 0; mesh < meshPoints.Count; mesh++)
            {
                Vector3 direction;
                Vector3 scale = Vector3.one;

                if (mesh == meshPoints.Count - 1)
                {
                    meshBuilding = isRoofEdgeRow ? roofEdgeInstance : wallInstance;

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

                    if (isRoofEdgeRow) meshBuilding = roofEdgeInstance;
                }

                position = meshPoints[mesh] + new Vector3(0, floor * wallInstance.bounds.size.y);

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

        List<CombineInstance> roofInstances = new();

        AddRoof(roofInstances, roofInstance, meshPoints[0].y + floorsNumber * wallInstance.bounds.size.y);

        if (instances.Count == 0) return;

        instances = CombineBySubMeshIndex(instances);
        instances.AddRange(CombineBySubMeshIndex(roofInstances));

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

    private void AddRoof(List<CombineInstance> roofInstances, Mesh roofInstance, float roofHeight)
    {
        if (roofInstance == null || meshPoints.Count < 3) return;

        Vector3 tileSize = roofInstance.bounds.size;

        if (tileSize.x < 0.001f || tileSize.z < 0.001f) return;

        Vector3 gridRight = meshPoints[1] - meshPoints[0];
        gridRight.y = 0f;

        if (gridRight.sqrMagnitude < 0.0001f) return;

        gridRight.Normalize();

        Vector3 gridForward = Vector3.Cross(gridRight, Vector3.up);

        List<Vector2> outline = new();

        Vector2 outlineMin = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 outlineMax = new Vector2(float.MinValue, float.MinValue);

        foreach (Vector3 point in meshPoints)
        {
            Vector2 gridPoint = new Vector2(Vector3.Dot(point, gridRight), Vector3.Dot(point, gridForward));

            outline.Add(gridPoint);
            outlineMin = Vector2.Min(outlineMin, gridPoint);
            outlineMax = Vector2.Max(outlineMax, gridPoint);
        }

        int tileColumns = Mathf.CeilToInt((outlineMax.x - outlineMin.x) / tileSize.x);
        int tileRows = Mathf.CeilToInt((outlineMax.y - outlineMin.y) / tileSize.z);

        if ((long)tileColumns * tileRows > 2000)
        {
            Debug.LogWarning("BuildingGenerator: roof tile is too small for this building, roof skipped");
            return;
        }

        Quaternion tileRotation = Quaternion.LookRotation(gridForward, Vector3.up);

        Vector3 pivotOffset = tileRotation * roofInstance.bounds.min;

        for (int row = 0; row < tileRows; row++)
        {
            for (int column = 0; column < tileColumns; column++)
            {
                Vector2 cellCorner = new Vector2(outlineMin.x + column * tileSize.x, outlineMin.y + row * tileSize.z);
                Vector2 cellCenter = cellCorner + new Vector2(tileSize.x, tileSize.z) * 0.5f;

                if (!IsInsidePolygon(cellCenter, outline)) continue;

                Vector3 cornerPosition = gridRight * cellCorner.x + gridForward * cellCorner.y + Vector3.up * roofHeight;
                Matrix4x4 tileMatrix = Matrix4x4.TRS(cornerPosition - pivotOffset, tileRotation, Vector3.one);

                for (int subMesh = 0; subMesh < roofInstance.subMeshCount; subMesh++)
                {
                    CombineInstance tile = new CombineInstance();
                    tile.mesh = roofInstance;
                    tile.transform = tileMatrix;
                    tile.subMeshIndex = subMesh;
                    roofInstances.Add(tile);
                }
            }
        }
    }

    private static bool IsInsidePolygon(Vector2 point, List<Vector2> polygon)
    {
        bool inside = false;

        for (int vertexIndex = 0, previousIndex = polygon.Count - 1; vertexIndex < polygon.Count; previousIndex = vertexIndex++)
        {
            Vector2 vertex = polygon[vertexIndex];
            Vector2 previousVertex = polygon[previousIndex];

            bool crossesHeight = (vertex.y > point.y) != (previousVertex.y > point.y);

            if (crossesHeight && point.x < (previousVertex.x - vertex.x) * (point.y - vertex.y) / (previousVertex.y - vertex.y) + vertex.x)
            {
                inside = !inside;
            }
        }

        return inside;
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
