using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MapColliderApplier
{
    private const float DefaultDepth = 2f;
    private const string UndoName = "Generate Map Box Colliders";
    private const string CollidersPropertyName = "_colliders";

    public static BoxCollider[] GetExisting(MapBounds mapBounds, out float depth, out float centerZ)
    {
        SerializedObject serializedBounds = new SerializedObject(mapBounds);
        SerializedProperty colliderReferences = serializedBounds.FindProperty(CollidersPropertyName);

        if (colliderReferences == null || !colliderReferences.isArray)
            throw new InvalidOperationException("MapBounds must have a serialized _colliders array or list.");

        BoxCollider[] existing = mapBounds.GetComponents<BoxCollider>();

        foreach (BoxCollider child in mapBounds.GetComponentsInChildren<BoxCollider>(true))
        {
            if (child.gameObject != mapBounds.gameObject)
                throw new InvalidOperationException("Existing colliders must be on MapBounds itself, not on its children.");
        }

        for (int i = 0; i < colliderReferences.arraySize; i++)
        {
            BoxCollider referenced = colliderReferences.GetArrayElementAtIndex(i).objectReferenceValue as BoxCollider;

            if (referenced != null && referenced.gameObject != mapBounds.gameObject)
                throw new InvalidOperationException("MapBounds references a collider on another GameObject.");
        }

        depth = existing.Length > 0 ? existing[0].size.z : DefaultDepth;
        centerZ = existing.Length > 0 ? existing[0].center.z : 0f;

        if (depth <= 0f)
            throw new InvalidOperationException("Set a positive collider Size Z first.");

        return existing;
    }

    public static void Apply(MapBounds mapBounds, BoxCollider[] existing, List<Bounds> boxes)
    {
        SerializedObject serializedBounds = new SerializedObject(mapBounds);
        SerializedProperty colliderReferences;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName(UndoName);

        try
        {
            List<BoxCollider> generated = new List<BoxCollider>(boxes.Count);

            for (int i = 0; i < boxes.Count; i++)
            {
                BoxCollider collider = i < existing.Length ? existing[i] : Undo.AddComponent<BoxCollider>(mapBounds.gameObject);

                Undo.RecordObject(collider, UndoName);
                collider.center = boxes[i].center;
                collider.size = boxes[i].size;
                collider.isTrigger = true;
                collider.enabled = true;
                RecordChanges(collider);
                generated.Add(collider);
            }

            for (int i = boxes.Count; i < existing.Length; i++)
            {
                Undo.RecordObject(existing[i], UndoName);
                existing[i].enabled = false;
                RecordChanges(existing[i]);
            }

            serializedBounds.Update();
            colliderReferences = serializedBounds.FindProperty(CollidersPropertyName);
            colliderReferences.arraySize = generated.Count;

            for (int i = 0; i < generated.Count; i++)
                colliderReferences.GetArrayElementAtIndex(i).objectReferenceValue = generated[i];

            serializedBounds.ApplyModifiedProperties();
            RecordChanges(mapBounds);
            EditorSceneManager.MarkSceneDirty(mapBounds.gameObject.scene);
            Undo.CollapseUndoOperations(undoGroup);
            SceneView.RepaintAll();
        }
        catch
        {
            Undo.RevertAllDownToGroup(undoGroup);
            throw;
        }
    }

    private static void RecordChanges(UnityEngine.Object target)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(target))
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);

        EditorUtility.SetDirty(target);
    }
}
