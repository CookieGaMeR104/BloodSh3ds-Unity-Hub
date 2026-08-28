using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class UtilityShed : EditorWindow
{
    private enum Tab
    {
        Combine,
        Decombine,
        Static,
        ProBuilder,
        QuickActions,
        GTagProjectFixer,
        Baker
    }

    private Tab currentTab = Tab.Combine;

    // =========================================================
    // COMBINE SETTINGS
    // =========================================================

    private bool includeChildren = true;
    private bool preserveMaterials = true;
    private bool deleteOriginals = true;
    private bool createParent = true;
    private bool addMeshCollider = false;
    private bool makeCombinedStatic = true;
    private bool recalculateNormals = true;
    private bool recalculateTangents = true;
    private bool recalculateBounds = true;

    private string combinedObjectName = "Combined Mesh";

    // =========================================================
    // DECOMBINE SETTINGS
    // =========================================================

    private bool deleteDecombineOriginal = false;
    private bool preserveTransforms = true;
    private bool copyMaterials = true;
    private bool makeDecombinedStatic = false;

    private string decombineName = "Part";

    // =========================================================
    // STATIC SETTINGS
    // =========================================================

    private bool includeStaticChildren = true;
    private bool navigationStatic = false;
    private bool occluderStatic = false;
    private bool occludeeStatic = false;
    private bool batchingStatic = true;
    private bool reflectionProbeStatic = false;
    private bool contributeGI = false;

    // =========================================================
    // GENERAL
    // =========================================================

    private Vector2 scroll;
    private bool showAdvanced = true;

    private GUIStyle headerStyle;
    private GUIStyle boxStyle;

    // =========================================================
    // GTAG PROJECT FIXER SETTINGS
    // =========================================================

    private string fixerProjectPath = "";
    private string fixerFixesFolder = "Fixes";
    private bool fixerInstallPackages = true;
    private bool fixerCheckScripts = true;
    private bool fixerReplaceBrokenScripts = true;
    private bool fixerCreateBackups = true;
    private Vector2 fixerScroll;
    private string fixerStatus = "Ready.";

    [MenuItem("Tools/ANG3lICs Utility Window")]
    public static void OpenWindow()
    {
        ANG3lICs_Utility_Window window =
            GetWindow<ANG3lICs_Utility_Window>();

        window.titleContent =
            new GUIContent("ANG3lICs Utility Window");

        window.minSize =
            new Vector2(500, 550);

        window.Show();
    }

    private void OnEnable()
    {
        BuildStyles();
    }

    private void BuildStyles()
    {
        headerStyle =
            new GUIStyle(EditorStyles.boldLabel);

        headerStyle.fontSize = 15;

        boxStyle =
            new GUIStyle("HelpBox");
    }

    private void OnGUI()
    {
        if (headerStyle == null)
            BuildStyles();

        DrawHeader();
        DrawTabs();

        scroll =
            EditorGUILayout.BeginScrollView(scroll);

        GUILayout.Space(8);

        switch (currentTab)
        {
            case Tab.Combine:
                DrawCombineTab();
                break;

            case Tab.Decombine:
                DrawDecombineTab();
                break;

            case Tab.Static:
                DrawStaticTab();
                break;

            case Tab.ProBuilder:
                DrawProBuilderTab();
                break;

            case Tab.QuickActions:
                DrawQuickActionsTab();
                break;

            case Tab.GTagProjectFixer:
                DrawGTagProjectFixerTab();
                break;

            case Tab.Baker:
                DrawBakerTab();
                break;
        }

        EditorGUILayout.EndScrollView();

        GUILayout.Space(5);

        DrawBottomBar();
    }

    // =========================================================
    // HEADER
    // =========================================================

    private void DrawHeader()
    {
        EditorGUILayout.BeginVertical(boxStyle);

        EditorGUILayout.LabelField(
            "ANG3lICs Utility Window",
            headerStyle
        );

        EditorGUILayout.LabelField(
            "Advanced Mesh & Hierarchy Tools",
            EditorStyles.miniLabel
        );

        GUILayout.Space(5);

        EditorGUILayout.LabelField(
            "Selected Objects: " +
            Selection.gameObjects.Length
        );

        EditorGUILayout.EndVertical();

        GUILayout.Space(5);
    }

    // =========================================================
    // TABS
    // =========================================================

    private void DrawTabs()
    {
        EditorGUILayout.BeginHorizontal();

        DrawTabButton("Combine", Tab.Combine);
        DrawTabButton("Decombine", Tab.Decombine);
        DrawTabButton("Static", Tab.Static);
        DrawTabButton("ProBuilder", Tab.ProBuilder);
        DrawTabButton("Quick", Tab.QuickActions);
        DrawTabButton("GTag Fixer", Tab.GTagProjectFixer);
        DrawTabButton("Baker", Tab.Baker);

        EditorGUILayout.EndHorizontal();
    }

    private void DrawTabButton(
        string label,
        Tab tab
    )
    {
        bool selected =
            currentTab == tab;

        Color oldColor =
            GUI.backgroundColor;

        if (selected)
        {
            GUI.backgroundColor =
                new Color(
                    0.35f,
                    0.65f,
                    1f
                );
        }

        if (GUILayout.Button(
            label,
            GUILayout.Height(32)
        ))
        {
            currentTab = tab;
        }

        GUI.backgroundColor =
            oldColor;
    }

    // =========================================================
    // COMBINE TAB
    // =========================================================

    private void DrawCombineTab()
    {
        SectionTitle("Combine Meshes");

        EditorGUILayout.HelpBox(
            "Combines MeshFilters from the selected Hierarchy objects.",
            MessageType.Info
        );

        GUILayout.Space(8);

        includeChildren =
            EditorGUILayout.Toggle(
                "Include Children",
                includeChildren
            );

        preserveMaterials =
            EditorGUILayout.Toggle(
                "Preserve Materials",
                preserveMaterials
            );

        deleteOriginals =
            EditorGUILayout.Toggle(
                "Delete Originals",
                deleteOriginals
            );

        createParent =
            EditorGUILayout.Toggle(
                "Create Result Parent",
                createParent
            );

        addMeshCollider =
            EditorGUILayout.Toggle(
                "Add Mesh Collider",
                addMeshCollider
            );

        makeCombinedStatic =
            EditorGUILayout.Toggle(
                "Make Result Static",
                makeCombinedStatic
            );

        GUILayout.Space(10);

        combinedObjectName =
            EditorGUILayout.TextField(
                "Object Name",
                combinedObjectName
            );

        GUILayout.Space(10);

        showAdvanced =
            EditorGUILayout.Foldout(
                showAdvanced,
                "Advanced Mesh Settings",
                true
            );

        if (showAdvanced)
        {
            EditorGUILayout.BeginVertical(boxStyle);

            recalculateNormals =
                EditorGUILayout.Toggle(
                    "Recalculate Normals",
                    recalculateNormals
                );

            recalculateTangents =
                EditorGUILayout.Toggle(
                    "Recalculate Tangents",
                    recalculateTangents
                );

            recalculateBounds =
                EditorGUILayout.Toggle(
                    "Recalculate Bounds",
                    recalculateBounds
                );

            EditorGUILayout.EndVertical();
        }

        GUILayout.Space(12);

        if (GUILayout.Button(
            "COMBINE SELECTED MESHES",
            GUILayout.Height(45)
        ))
        {
            CombineSelectedMeshes();
        }

        GUILayout.Space(5);

        if (GUILayout.Button(
            "COMBINE + STATIC",
            GUILayout.Height(35)
        ))
        {
            CombineSelectedMeshes();
            SetSelectedStatic();
        }
    }

    // =========================================================
    // DECOMBINE TAB
    // =========================================================

    private void DrawDecombineTab()
    {
        SectionTitle("Decombine Meshes");

        EditorGUILayout.HelpBox(
            "Splits a mesh into separate GameObjects based on submeshes.",
            MessageType.Info
        );

        GUILayout.Space(8);

        deleteDecombineOriginal =
            EditorGUILayout.Toggle(
                "Delete Original",
                deleteDecombineOriginal
            );

        preserveTransforms =
            EditorGUILayout.Toggle(
                "Preserve Transforms",
                preserveTransforms
            );

        copyMaterials =
            EditorGUILayout.Toggle(
                "Copy Materials",
                copyMaterials
            );

        makeDecombinedStatic =
            EditorGUILayout.Toggle(
                "Make Parts Static",
                makeDecombinedStatic
            );

        GUILayout.Space(8);

        decombineName =
            EditorGUILayout.TextField(
                "Part Prefix",
                decombineName
            );

        GUILayout.Space(12);

        if (GUILayout.Button(
            "DECOMBINE SELECTED",
            GUILayout.Height(45)
        ))
        {
            DecombineSelectedMeshes();
        }

        GUILayout.Space(5);

        if (GUILayout.Button(
            "DECOMBINE + STATIC",
            GUILayout.Height(35)
        ))
        {
            DecombineSelectedMeshes();
            SetSelectedStatic();
        }
    }

    // =========================================================
    // STATIC TAB
    // =========================================================

    private void DrawStaticTab()
    {
        SectionTitle("Static Settings");

        EditorGUILayout.HelpBox(
            "Apply Unity static flags to selected objects.",
            MessageType.Info
        );

        GUILayout.Space(8);

        includeStaticChildren =
            EditorGUILayout.Toggle(
                "Include Children",
                includeStaticChildren
            );

        batchingStatic =
            EditorGUILayout.Toggle(
                "Batching Static",
                batchingStatic
            );

        navigationStatic =
            EditorGUILayout.Toggle(
                "Navigation Static",
                navigationStatic
            );

        occluderStatic =
            EditorGUILayout.Toggle(
                "Occluder Static",
                occluderStatic
            );

        occludeeStatic =
            EditorGUILayout.Toggle(
                "Occludee Static",
                occludeeStatic
            );

        reflectionProbeStatic =
            EditorGUILayout.Toggle(
                "Reflection Probe Static",
                reflectionProbeStatic
            );

        contributeGI =
            EditorGUILayout.Toggle(
                "Contribute GI",
                contributeGI
            );

        GUILayout.Space(15);

        if (GUILayout.Button(
            "APPLY STATIC SETTINGS",
            GUILayout.Height(45)
        ))
        {
            ApplyDetailedStaticSettings();
        }

        GUILayout.Space(5);

        if (GUILayout.Button(
            "MAKE EVERYTHING STATIC",
            GUILayout.Height(35)
        ))
        {
            MakeEverythingStatic();
        }
    }

    // =========================================================
    // PROBUILDER TAB
    // =========================================================

    private void DrawProBuilderTab()
    {
        SectionTitle("ProBuilder Tools");

        EditorGUILayout.HelpBox(
            "Convert selected Mesh objects into ProBuilder objects.",
            MessageType.Info
        );

        GUILayout.Space(12);

        if (GUILayout.Button(
            "PROBUILDERIZE SELECTED",
            GUILayout.Height(45)
        ))
        {
            ProBuilderizeSelected();
        }

        GUILayout.Space(8);

        if (GUILayout.Button(
            "STATIC + PROBUILDERIZE",
            GUILayout.Height(40)
        ))
        {
            SetSelectedStatic();
            ProBuilderizeSelected();
        }

        GUILayout.Space(8);

        EditorGUILayout.HelpBox(
            "Requires Unity ProBuilder to be installed.",
            MessageType.Warning
        );
    }

    // =========================================================
    // QUICK ACTIONS
    // =========================================================

    private void DrawQuickActionsTab()
    {
        SectionTitle("Quick Actions");

        EditorGUILayout.HelpBox(
            "Perform multiple operations with one click.",
            MessageType.Info
        );

        GUILayout.Space(12);

        QuickButton(
            "COMBINE → STATIC",
            () =>
            {
                CombineSelectedMeshes();
                SetSelectedStatic();
            }
        );

        QuickButton(
            "COMBINE → PROBUILDER",
            () =>
            {
                CombineSelectedMeshes();
                ProBuilderizeSelected();
            }
        );

        QuickButton(
            "COMBINE → STATIC → PROBUILDER",
            () =>
            {
                CombineSelectedMeshes();
                SetSelectedStatic();
                ProBuilderizeSelected();
            }
        );

        QuickButton(
            "DECOMBINE → STATIC",
            () =>
            {
                DecombineSelectedMeshes();
                SetSelectedStatic();
            }
        );

        QuickButton(
            "STATIC → PROBUILDER",
            () =>
            {
                SetSelectedStatic();
                ProBuilderizeSelected();
            }
        );

        GUILayout.Space(10);

        if (GUILayout.Button(
            "FULL PIPELINE",
            GUILayout.Height(55)
        ))
        {
            FullPipeline();
        }
    }

    // =========================================================
    // COMBINE
    // =========================================================

    private void CombineSelectedMeshes()
    {
        GameObject[] selected =
            Selection.gameObjects;

        if (selected.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        List<MeshFilter> filters =
            new List<MeshFilter>();

        foreach (GameObject obj in selected)
        {
            if (includeChildren)
            {
                MeshFilter[] childFilters =
                    obj.GetComponentsInChildren<MeshFilter>(
                        true
                    );

                foreach (MeshFilter filter in childFilters)
                {
                    if (filter.sharedMesh != null)
                        filters.Add(filter);
                }
            }
            else
            {
                MeshFilter filter =
                    obj.GetComponent<MeshFilter>();

                if (filter != null &&
                    filter.sharedMesh != null)
                {
                    filters.Add(filter);
                }
            }
        }

        if (filters.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "ANG3lICs Utility Window",
                "No valid MeshFilters were found.",
                "OK"
            );

            return;
        }

        if (deleteOriginals)
        {
            bool confirm =
                EditorUtility.DisplayDialog(
                    "Delete Originals?",
                    "The original mesh objects will be deleted " +
                    "after the combined mesh is created.",
                    "Continue",
                    "Cancel"
                );

            if (!confirm)
                return;
        }

        GameObject result =
            new GameObject(
                combinedObjectName
            );

        Undo.RegisterCreatedObjectUndo(
            result,
            "Create Combined Mesh"
        );

        MeshFilter resultFilter =
            result.AddComponent<MeshFilter>();

        MeshRenderer resultRenderer =
            result.AddComponent<MeshRenderer>();

        List<CombineInstance> combines =
            new List<CombineInstance>();

        List<Material> materials =
            new List<Material>();

        Transform reference =
            selected[0].transform;

        result.transform.position =
            reference.position;

        result.transform.rotation =
            reference.rotation;

        if (createParent)
        {
            GameObject parent =
                new GameObject(
                    combinedObjectName +
                    " Parent"
                );

            Undo.RegisterCreatedObjectUndo(
                parent,
                "Create Mesh Parent"
            );

            parent.transform.position =
                reference.position;

            parent.transform.rotation =
                reference.rotation;

            result.transform.SetParent(
                parent.transform,
                true
            );
        }

        foreach (MeshFilter filter in filters)
        {
            Mesh mesh =
                filter.sharedMesh;

            if (mesh == null)
                continue;

            Renderer renderer =
                filter.GetComponent<Renderer>();

            if (preserveMaterials &&
                renderer != null)
            {
                Material[] rendererMaterials =
                    renderer.sharedMaterials;

                for (
                    int sub = 0;
                    sub < mesh.subMeshCount;
                    sub++
                )
                {
                    CombineInstance ci =
                        new CombineInstance();

                    ci.mesh =
                        mesh;

                    ci.subMeshIndex =
                        sub;

                    ci.transform =
                        result.transform.worldToLocalMatrix *
                        filter.transform.localToWorldMatrix;

                    combines.Add(ci);

                    if (sub <
                        rendererMaterials.Length)
                    {
                        materials.Add(
                            rendererMaterials[sub]
                        );
                    }
                    else
                    {
                        materials.Add(null);
                    }
                }
            }
            else
            {
                CombineInstance ci =
                    new CombineInstance();

                ci.mesh =
                    mesh;

                ci.subMeshIndex =
                    0;

                ci.transform =
                    result.transform.worldToLocalMatrix *
                    filter.transform.localToWorldMatrix;

                combines.Add(ci);

                materials.Add(null);
            }
        }

        Mesh combinedMesh =
            new Mesh();

        combinedMesh.name =
            combinedObjectName +
            " Mesh";

        combinedMesh.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;

        if (preserveMaterials)
        {
            combinedMesh.CombineMeshes(
                combines.ToArray(),
                false,
                true
            );

            resultRenderer.sharedMaterials =
                materials.ToArray();
        }
        else
        {
            combinedMesh.CombineMeshes(
                combines.ToArray(),
                true,
                true
            );
        }

        if (recalculateNormals)
            combinedMesh.RecalculateNormals();

        if (recalculateTangents)
        {
            try
            {
                combinedMesh.RecalculateTangents();
            }
            catch
            {
                Debug.LogWarning(
                    "Could not recalculate tangents."
                );
            }
        }

        if (recalculateBounds)
            combinedMesh.RecalculateBounds();

        resultFilter.sharedMesh =
            combinedMesh;

        if (addMeshCollider)
        {
            MeshCollider collider =
                result.AddComponent<MeshCollider>();

            collider.sharedMesh =
                combinedMesh;
        }

        if (makeCombinedStatic)
            result.isStatic = true;

        if (deleteOriginals)
        {
            HashSet<GameObject> originals =
                new HashSet<GameObject>();

            foreach (MeshFilter filter in filters)
            {
                if (filter != null)
                    originals.Add(
                        filter.gameObject
                    );
            }

            foreach (GameObject obj in originals)
            {
                if (obj != result)
                    Undo.DestroyObjectImmediate(
                        obj
                    );
            }
        }

        Selection.activeGameObject =
            result;

        EditorGUIUtility.PingObject(
            result
        );

        Debug.Log(
            "[ANG3lICs Utility Window] Combined " +
            filters.Count +
            " MeshFilters."
        );
    }

    // =========================================================
    // DECOMBINE
    // =========================================================

    private void DecombineSelectedMeshes()
    {
        GameObject[] selected =
            Selection.gameObjects;

        if (selected.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        List<GameObject> created =
            new List<GameObject>();

        foreach (GameObject source in selected)
        {
            MeshFilter filter =
                source.GetComponent<MeshFilter>();

            MeshRenderer renderer =
                source.GetComponent<MeshRenderer>();

            if (filter == null ||
                filter.sharedMesh == null)
                continue;

            Mesh mesh =
                filter.sharedMesh;

            if (mesh.subMeshCount <= 1)
            {
                Debug.LogWarning(
                    source.name +
                    " has only one submesh."
                );

                continue;
            }

            for (
                int sub = 0;
                sub < mesh.subMeshCount;
                sub++
            )
            {
                Mesh newMesh =
                    ExtractSubMesh(
                        mesh,
                        sub
                    );

                GameObject part =
                    new GameObject(
                        decombineName +
                        "_" +
                        sub
                    );

                Undo.RegisterCreatedObjectUndo(
                    part,
                    "Decombine Mesh"
                );

                if (preserveTransforms)
                {
                    part.transform.SetParent(
                        source.transform.parent,
                        false
                    );

                    part.transform.localPosition =
                        source.transform.localPosition;

                    part.transform.localRotation =
                        source.transform.localRotation;

                    part.transform.localScale =
                        source.transform.localScale;
                }
                else
                {
                    part.transform.position =
                        source.transform.position;

                    part.transform.rotation =
                        source.transform.rotation;

                    part.transform.localScale =
                        source.transform.localScale;
                }

                MeshFilter newFilter =
                    part.AddComponent<MeshFilter>();

                MeshRenderer newRenderer =
                    part.AddComponent<MeshRenderer>();

                newFilter.sharedMesh =
                    newMesh;

                if (copyMaterials &&
                    renderer != null &&
                    sub <
                    renderer.sharedMaterials.Length)
                {
                    newRenderer.sharedMaterial =
                        renderer.sharedMaterials[sub];
                }

                if (makeDecombinedStatic)
                    part.isStatic = true;

                created.Add(part);
            }

            if (deleteDecombineOriginal)
            {
                Undo.DestroyObjectImmediate(
                    source
                );
            }
        }

        if (created.Count > 0)
        {
            Selection.objects =
                created.ToArray();

            Debug.Log(
                "[ANG3lICs Utility Window] Created " +
                created.Count +
                " mesh parts."
            );
        }
    }

    // =========================================================
    // EXTRACT SUBMESH
    // =========================================================

    private Mesh ExtractSubMesh(
        Mesh source,
        int subMesh
    )
    {
        int[] triangles =
            source.GetTriangles(subMesh);

        Vector3[] vertices =
            source.vertices;

        Vector3[] normals =
            source.normals;

        Vector4[] tangents =
            source.tangents;

        Vector2[] uv =
            source.uv;

        Dictionary<int, int> map =
            new Dictionary<int, int>();

        List<Vector3> newVertices =
            new List<Vector3>();

        List<Vector3> newNormals =
            new List<Vector3>();

        List<Vector4> newTangents =
            new List<Vector4>();

        List<Vector2> newUV =
            new List<Vector2>();

        List<int> newTriangles =
            new List<int>();

        foreach (int oldIndex in triangles)
        {
            if (!map.ContainsKey(oldIndex))
            {
                int newIndex =
                    newVertices.Count;

                map.Add(
                    oldIndex,
                    newIndex
                );

                newVertices.Add(
                    vertices[oldIndex]
                );

                if (normals != null &&
                    normals.Length ==
                    vertices.Length)
                {
                    newNormals.Add(
                        normals[oldIndex]
                    );
                }

                if (tangents != null &&
                    tangents.Length ==
                    vertices.Length)
                {
                    newTangents.Add(
                        tangents[oldIndex]
                    );
                }

                if (uv != null &&
                    uv.Length ==
                    vertices.Length)
                {
                    newUV.Add(
                        uv[oldIndex]
                    );
                }
            }

            newTriangles.Add(
                map[oldIndex]
            );
        }

        Mesh result =
            new Mesh();

        result.name =
            "Extracted Mesh";

        result.SetVertices(
            newVertices
        );

        result.SetTriangles(
            newTriangles,
            0
        );

        if (newNormals.Count ==
            newVertices.Count)
        {
            result.SetNormals(
                newNormals
            );
        }
        else
        {
            result.RecalculateNormals();
        }

        if (newTangents.Count ==
            newVertices.Count)
        {
            result.SetTangents(
                newTangents
            );
        }

        if (newUV.Count ==
            newVertices.Count)
        {
            result.SetUVs(
                0,
                newUV
            );
        }

        result.RecalculateBounds();

        return result;
    }

    // =========================================================
    // STATIC
    // =========================================================

    private void SetSelectedStatic()
    {
        GameObject[] selected =
            Selection.gameObjects;

        if (selected.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        foreach (GameObject obj in selected)
        {
            ApplyStaticFlags(obj);

            if (includeStaticChildren)
            {
                foreach (
                    Transform child
                    in obj.GetComponentsInChildren<Transform>(
                        true
                    )
                )
                {
                    ApplyStaticFlags(
                        child.gameObject
                    );
                }
            }
        }

        Debug.Log(
            "[ANG3lICs Utility Window] Static settings applied."
        );
    }

    private void ApplyStaticFlags(
        GameObject obj
    )
    {
        Undo.RecordObject(
            obj,
            "Apply Static Settings"
        );

        StaticEditorFlags flags =
            0;

        if (batchingStatic)
            flags |=
                StaticEditorFlags.BatchingStatic;

        if (navigationStatic)
            flags |=
                StaticEditorFlags.NavigationStatic;

        if (occluderStatic)
            flags |=
                StaticEditorFlags.OccluderStatic;

        if (occludeeStatic)
            flags |=
                StaticEditorFlags.OccludeeStatic;

        if (reflectionProbeStatic)
            flags |=
                StaticEditorFlags.ReflectionProbeStatic;

        if (contributeGI)
            flags |=
                StaticEditorFlags.ContributeGI;

        GameObjectUtility.SetStaticEditorFlags(
            obj,
            flags
        );

        obj.isStatic = true;
    }

    private void ApplyDetailedStaticSettings()
    {
        SetSelectedStatic();
    }

    private void MakeEverythingStatic()
    {
        GameObject[] selected =
            Selection.gameObjects;

        if (selected.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        foreach (GameObject obj in selected)
        {
            Undo.RecordObject(
                obj,
                "Make Static"
            );

            obj.isStatic = true;

            if (includeStaticChildren)
            {
                foreach (
                    Transform child
                    in obj.GetComponentsInChildren<Transform>(
                        true
                    )
                )
                {
                    Undo.RecordObject(
                        child.gameObject,
                        "Make Static"
                    );

                    child.gameObject.isStatic =
                        true;
                }
            }
        }
    }

    // =========================================================
    // PROBUILDER
    // =========================================================

    private void ProBuilderizeSelected()
    {
        if (Selection.gameObjects.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        string[] menuPaths =
        {
            "Tools/ProBuilder/Object/ProBuilderize",
            "Tools/ProBuilder/Object/Pro Builderize"
        };

        bool executed = false;

        foreach (string path in menuPaths)
        {
            if (EditorApplication.ExecuteMenuItem(path))
            {
                executed = true;
                break;
            }
        }

        if (!executed)
        {
            EditorUtility.DisplayDialog(
                "ProBuilder Not Found",
                "ProBuilderize could not be found.\n\n" +
                "Install ProBuilder from:\n" +
                "Window > Package Manager",
                "OK"
            );

            return;
        }

        Debug.Log(
            "[ANG3lICs Utility Window] ProBuilderize executed."
        );
    }

    // =========================================================
    // FULL PIPELINE
    // =========================================================

    private void FullPipeline()
    {
        if (Selection.gameObjects.Length == 0)
        {
            ShowNoSelection();
            return;
        }

        bool confirm =
            EditorUtility.DisplayDialog(
                "Run Full Pipeline?",
                "This will:\n\n" +
                "• Combine selected meshes\n" +
                "• Apply static settings\n" +
                "• ProBuilderize the result\n\n" +
                "Continue?",
                "Run",
                "Cancel"
            );

        if (!confirm)
            return;

        CombineSelectedMeshes();
        SetSelectedStatic();
        ProBuilderizeSelected();
    }

    // =========================================================
    // BAKER
    // =========================================================

    private Renderer bakerTargetRenderer;
    [Range(0f, 1f)] private float bakerDarknessMultiplier = 0.5f;

    private void DrawBakerTab()
    {
        SectionTitle("Baker - Make Object Darker");

        EditorGUILayout.HelpBox(
            "Darkens the selected Renderer while preserving its original alpha.",
            MessageType.Info
        );

        bakerTargetRenderer = (Renderer)EditorGUILayout.ObjectField(
            "Target Renderer",
            bakerTargetRenderer,
            typeof(Renderer),
            true
        );

        bakerDarknessMultiplier = EditorGUILayout.Slider(
            "Darkness Multiplier",
            bakerDarknessMultiplier,
            0f,
            1f
        );

        GUILayout.Space(10);

        if (GUILayout.Button("USE SELECTED RENDERER", GUILayout.Height(32)))
        {
            if (Selection.activeGameObject != null)
                bakerTargetRenderer = Selection.activeGameObject.GetComponent<Renderer>();
        }

        if (GUILayout.Button("MAKE OBJECT DARKER", GUILayout.Height(45)))
            MakeBakerObjectDarker();
    }

    private void MakeBakerObjectDarker()
    {
        if (bakerTargetRenderer == null)
        {
            EditorUtility.DisplayDialog(
                "Baker",
                "Assign a Target Renderer or select an object with a Renderer.",
                "OK"
            );
            return;
        }

        Undo.RecordObject(bakerTargetRenderer, "Make Object Darker");

        Material material = bakerTargetRenderer.material;
        if (material == null || !material.HasProperty("_Color"))
        {
            EditorUtility.DisplayDialog(
                "Baker",
                "The target material does not have a color property.",
                "OK"
            );
            return;
        }

        Color currentColor = material.color;
        Color darkerColor = currentColor * bakerDarknessMultiplier;
        darkerColor.a = currentColor.a;
        material.color = darkerColor;

        EditorUtility.SetDirty(bakerTargetRenderer);
        Debug.Log("[ANG3lICs Utility Window] Baker darkened " + bakerTargetRenderer.name + ".");
    }

    // =========================================================
    // GTAG PROJECT FIXER
    // =========================================================

    private void DrawGTagProjectFixerTab()
    {
        SectionTitle("GTagProjectFixer");

        EditorGUILayout.HelpBox(
            "Repairs common Unity project setup issues. It can add the requested "
            + "Unity packages, scan C# files for basic structural errors, and "
            + "replace broken scripts with same-named files from Fixes/.",
            MessageType.Info
        );

        fixerScroll = EditorGUILayout.BeginScrollView(fixerScroll);

        fixerProjectPath = EditorGUILayout.TextField(
            "Project Path",
            fixerProjectPath
        );

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Use Current Project"))
        {
            fixerProjectPath = Directory.GetParent(Application.dataPath).FullName;
            fixerStatus = "Using the current Unity project.";
        }

        if (GUILayout.Button("Browse"))
        {
            string selected = EditorUtility.OpenFolderPanel(
                "Select Unity Project",
                string.IsNullOrEmpty(fixerProjectPath)
                    ? Directory.GetParent(Application.dataPath).FullName
                    : fixerProjectPath,
                ""
            );

            if (!string.IsNullOrEmpty(selected))
                fixerProjectPath = selected;
        }
        EditorGUILayout.EndHorizontal();

        fixerFixesFolder = EditorGUILayout.TextField(
            "Fixes Folder",
            fixerFixesFolder
        );

        GUILayout.Space(8);

        fixerInstallPackages = EditorGUILayout.Toggle(
            "Install Missing Packages",
            fixerInstallPackages
        );

        fixerCheckScripts = EditorGUILayout.Toggle(
            "Check C# Scripts",
            fixerCheckScripts
        );

        fixerReplaceBrokenScripts = EditorGUILayout.Toggle(
            "Replace Broken Scripts",
            fixerReplaceBrokenScripts
        );

        fixerCreateBackups = EditorGUILayout.Toggle(
            "Create Backups",
            fixerCreateBackups
        );

        GUILayout.Space(10);

        if (GUILayout.Button(
            "RUN GTAG PROJECT FIXER",
            GUILayout.Height(48)
        ))
        {
            RunGTagProjectFixer();
        }

        GUILayout.Space(8);

        EditorGUILayout.HelpBox(
            fixerStatus,
            MessageType.None
        );

        EditorGUILayout.EndScrollView();
    }

    private void RunGTagProjectFixer()
    {
        string projectPath = fixerProjectPath;

        if (string.IsNullOrEmpty(projectPath))
            projectPath = Directory.GetParent(Application.dataPath).FullName;

        projectPath = Path.GetFullPath(projectPath);

        if (!Directory.Exists(Path.Combine(projectPath, "Assets")) ||
            !Directory.Exists(Path.Combine(projectPath, "ProjectSettings")))
        {
            fixerStatus = "Selected folder is not a Unity project. "
                + "It must contain Assets/ and ProjectSettings/.";
            return;
        }

        string fixesPath = Path.Combine(projectPath, fixerFixesFolder);
        string backupRoot = null;
        int packagesAdded = 0;
        int scriptsScanned = 0;
        int replacements = 0;
        List<string> errors = new List<string>();

        try
        {
            if (fixerInstallPackages)
                packagesAdded = GTagInstallPackages(projectPath);

            if (fixerCheckScripts)
            {
                if (fixerCreateBackups)
                {
                    backupRoot = Path.Combine(
                        projectPath,
                        "GTagProjectFixer_Backup_"
                        + DateTime.Now.ToString("yyyyMMdd_HHmmss")
                    );
                }

                string[] scripts = Directory.GetFiles(
                    Path.Combine(projectPath, "Assets"),
                    "*.cs",
                    SearchOption.AllDirectories
                );

                foreach (string script in scripts)
                {
                    if (script.Contains(Path.DirectorySeparatorChar + "Library" +
                        Path.DirectorySeparatorChar) ||
                        script.Contains(Path.DirectorySeparatorChar + "Temp" +
                        Path.DirectorySeparatorChar))
                        continue;

                    scriptsScanned++;
                    List<string> scriptErrors = GTagQuickCSharpChecks(script);

                    if (scriptErrors.Count == 0)
                        continue;

                    errors.Add(
                        Path.GetRelativePath(projectPath, script)
                        + ": "
                        + string.Join(", ", scriptErrors.ToArray())
                    );

                    if (!fixerReplaceBrokenScripts ||
                        !Directory.Exists(fixesPath))
                        continue;

                    string replacement = GTagFindSameNamedFix(
                        fixesPath,
                        Path.GetFileName(script)
                    );

                    if (string.IsNullOrEmpty(replacement))
                        continue;

                    if (fixerCreateBackups)
                        GTagBackupFile(script, projectPath, backupRoot);

                    File.Copy(replacement, script, true);
                    replacements++;
                }
            }

            AssetDatabase.Refresh();

            fixerStatus =
                "Finished.\n"
                + "Packages added: " + packagesAdded + "\n"
                + "Scripts scanned: " + scriptsScanned + "\n"
                + "Scripts replaced: " + replacements + "\n"
                + "Issues found: " + errors.Count
                + (errors.Count > 0
                    ? "\n\n" + string.Join("\n", errors.ToArray())
                    : "");
        }
        catch (Exception ex)
        {
            fixerStatus = "Fixer failed: " + ex.Message;
            Debug.LogException(ex);
        }
    }

    private int GTagInstallPackages(string projectPath)
    {
        string manifestPath = Path.Combine(
            projectPath,
            "Packages",
            "manifest.json"
        );

        if (!File.Exists(manifestPath))
            throw new FileNotFoundException(
                "Could not find Packages/manifest.json.",
                manifestPath
            );

        string json = File.ReadAllText(manifestPath);
        string[] packages =
        {
            "com.unity.textmeshpro",
            "com.unity.probuilder",
            "com.unity.animation.rigging",
            "com.unity.burst",
            "com.unity.xr.interaction.toolkit",
            "com.unity.inputsystem",
            "com.unity.timeline"
        };

        int added = 0;

        foreach (string packageId in packages)
        {
            if (json.Contains("\"" + packageId + "\""))
                continue;

            int dependencies = json.IndexOf("\"dependencies\"");
            if (dependencies < 0)
                throw new InvalidDataException(
                    "manifest.json does not contain dependencies."
                );

            int brace = json.IndexOf("{", dependencies);
            if (brace < 0)
                throw new InvalidDataException(
                    "Could not locate the dependencies object."
                );

            int insertAt = brace + 1;
            string entry = "\n    \"" + packageId
                + "\": \"latest-compatible\",";

            json = json.Insert(insertAt, entry);
            added++;
        }

        if (added > 0)
        {
            File.WriteAllText(manifestPath, json);
            AssetDatabase.Refresh();
        }

        return added;
    }

    private List<string> GTagQuickCSharpChecks(string path)
    {
        List<string> errors = new List<string>();
        string source = File.ReadAllText(path);

        if (source.IndexOf('\0') >= 0)
            errors.Add("Contains NUL bytes.");

        string stripped = Regex.Replace(
            source,
            @"//.*?$",
            "",
            RegexOptions.Multiline
        );

        stripped = Regex.Replace(
            stripped,
            @"/\*.*?\*/",
            "",
            RegexOptions.Singleline
        );

        stripped = Regex.Replace(
            stripped,
            "\"(?:\\\\.|[^\"\\\\])*\"",
            "\"\""
        );

        Dictionary<char, char> pairs =
            new Dictionary<char, char>
            {
                { '(', ')' },
                { '[', ']' },
                { '{', '}' }
            };

        Stack<char> stack = new Stack<char>();

        foreach (char ch in stripped)
        {
            if (pairs.ContainsKey(ch))
            {
                stack.Push(ch);
            }
            else if (ch == ')' || ch == ']' || ch == '}')
            {
                if (stack.Count == 0 ||
                    pairs[stack.Peek()] != ch)
                {
                    errors.Add("Unmatched '" + ch + "'.");
                    break;
                }

                stack.Pop();
            }
        }

        if (stack.Count > 0)
            errors.Add("Unclosed '" + stack.Peek() + "'.");

        return errors;
    }

    private string GTagFindSameNamedFix(
        string fixesPath,
        string fileName
    )
    {
        string exact = Path.Combine(fixesPath, fileName);

        if (File.Exists(exact))
            return exact;

        string[] matches = Directory.GetFiles(
            fixesPath,
            fileName,
            SearchOption.AllDirectories
        );

        return matches.Length > 0 ? matches[0] : null;
    }

    private void GTagBackupFile(
        string source,
        string projectPath,
        string backupRoot
    )
    {
        string relative = Path.GetRelativePath(
            projectPath,
            source
        );

        string destination = Path.Combine(
            backupRoot,
            relative
        );

        string directory = Path.GetDirectoryName(destination);

        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        File.Copy(source, destination, true);
    }

    // =========================================================
    // UI
    // =========================================================

    private void SectionTitle(
        string title
    )
    {
        GUILayout.Space(3);

        EditorGUILayout.LabelField(
            title,
            headerStyle
        );

        GUILayout.Space(4);
    }

    private void QuickButton(
        string text,
        Action action
    )
    {
        if (GUILayout.Button(
            text,
            GUILayout.Height(38)
        ))
        {
            action?.Invoke();
        }

        GUILayout.Space(4);
    }

    private void ShowNoSelection()
    {
        EditorUtility.DisplayDialog(
            "ANG3lICs Utility Window",
            "Select one or more GameObjects in the Hierarchy.",
            "OK"
        );
    }

    private void DrawBottomBar()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(
            "Select All Children",
            GUILayout.Height(25)
        ))
        {
            SelectAllChildren();
        }

        if (GUILayout.Button(
            "Refresh",
            GUILayout.Height(25)
        ))
        {
            Repaint();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void SelectAllChildren()
    {
        GameObject[] selected =
            Selection.gameObjects;

        HashSet<GameObject> objects =
            new HashSet<GameObject>();

        foreach (GameObject obj in selected)
        {
            foreach (
                Transform child
                in obj.GetComponentsInChildren<Transform>(
                    true
                )
            )
            {
                objects.Add(
                    child.gameObject
                );
            }
        }

        Selection.objects =
            new List<GameObject>(
                objects
            ).ToArray();
    }
}