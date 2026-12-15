using System.Linq;
using Alchemy.Hierarchy;
using UnityEditor;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Alchemy.Editor
{
    public sealed class HierarchyObjectProcessor : AssetPostprocessor
    {
        public void OnProcessScene(Scene scene, SceneImportContext sceneContext)
        {
            var settings = AlchemySettings.GetOrCreateSettings();

            var hierarchyObjects = scene.GetRootGameObjects()
                .SelectMany(x => x.GetComponentsInChildren<HierarchyObject>())
                .Where(x => x != null)
                .OrderByDescending(x => GetDepth(x.transform));

            foreach (var obj in hierarchyObjects)
            {
                if (obj == null) continue;

                switch (GetHierarchyObjectMode(obj))
                {
                    case HierarchyObjectMode.None:
                        break;
                    case HierarchyObjectMode.RemoveInPlayMode:
                        obj.transform.DetachChildren();
                        Object.DestroyImmediate(obj.gameObject);
                        break;
                    case HierarchyObjectMode.RemoveInBuild:
                        if (EditorApplication.isPlaying) break;
                        obj.transform.DetachChildren();
                        Object.DestroyImmediate(obj.gameObject);
                        break;
                }
            }
        }

        static HierarchyObjectMode GetHierarchyObjectMode(HierarchyObject obj)
        {
            return obj.HierarchyObjectMode != HierarchyObject.Mode.UseSettings
                ? (HierarchyObjectMode)(obj.HierarchyObjectMode - 1)
                : AlchemySettings.GetOrCreateSettings().HierarchyObjectMode;
        }

        static int GetDepth(Transform transform)
        {
            var depth = 0;
            var parent = transform.parent;
            while (parent != null)
            {
                depth++;
                parent = parent.parent;
            }
            return depth;
        }
    }
}
