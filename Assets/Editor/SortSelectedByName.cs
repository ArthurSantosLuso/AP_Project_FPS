using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SortSelectedByName
{
    // Shortcut: Ctrl+Alt+S (Cmd+Option+S on Mac)
    [MenuItem("Tools/Sort Selected By Name %&s")]
    private static void Sort()
    {
        var groups = Selection.transforms.GroupBy(t => (t.parent, t.gameObject.scene));

        foreach (var group in groups)
        {
            var (parent, scene) = group.Key;

            // All siblings in their current order
            var siblings = parent != null
                ? parent.Cast<Transform>().ToList()
                : scene.GetRootGameObjects().Select(g => g.transform).ToList();

            var selected = group.ToHashSet();
            var sorted = group.OrderBy(t => NaturalKey(t.name), StringComparer.OrdinalIgnoreCase).ToList();

            // Fill only the selected slots, so unselected objects stay where they are
            int next = 0;
            var newOrder = siblings.Select(t => selected.Contains(t) ? sorted[next++] : t).ToList();

            for (int i = 0; i < newOrder.Count; i++)
                Undo.SetSiblingIndex(newOrder[i], i, "Sort Selected By Name");

            EditorSceneManager.MarkSceneDirty(scene);
        }
    }

    [MenuItem("Tools/Sort Selected By Name %&s", true)]
    private static bool CanSort() => Selection.transforms.Length > 1;

    // Pads numbers so that (2) comes before (10)
    private static string NaturalKey(string name) =>
        Regex.Replace(name, @"\d+", m => m.Value.PadLeft(10, '0'));
}