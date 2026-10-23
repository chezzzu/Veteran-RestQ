using UnityEngine;
using UnityEditor;

public class BulkAddMeshCollider
{
    [MenuItem("Tools/City/Add Mesh Colliders to Selected")]
    static void AddColliders()
    {
        foreach (GameObject selected in Selection.gameObjects)
        {
            MeshFilter[] meshes =
                selected.GetComponentsInChildren<MeshFilter>(true);

            int added = 0;

            foreach (MeshFilter mesh in meshes)
            {
                if (mesh.sharedMesh == null)
                    continue;

                if (mesh.GetComponent<MeshCollider>() != null)
                    continue;

                Undo.AddComponent<MeshCollider>(mesh.gameObject);
                added++;
            }

            Debug.Log(
                selected.name + ": " + added + " Mesh Collider ditambahkan."
            );
        }
    }
}
