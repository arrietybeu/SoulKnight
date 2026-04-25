using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class FindMaterialUsers
{
	[MenuItem("Assets/Find Users Of This Asset", true)]
	private static bool Validate()
	{
		return Selection.activeObject != null && !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(Selection.activeObject));
	}

	[MenuItem("Assets/Find Users Of This Asset", false, 39)]
	private static void Run()
	{
		string targetPath = AssetDatabase.GetAssetPath(Selection.activeObject);
		string targetGuid = AssetDatabase.AssetPathToGUID(targetPath);

		Debug.Log("[FindUsers] Searching project for users of " + targetPath + " (guid " + targetGuid + ")");

		string[] guids = AssetDatabase.FindAssets("t:Prefab t:Scene t:Material t:ScriptableObject");
		List<string> hits = new List<string>();

		for (int i = 0; i < guids.Length; i++)
		{
			string path = AssetDatabase.GUIDToAssetPath(guids[i]);
			if (string.IsNullOrEmpty(path) || path == targetPath)
				continue;

			if (EditorUtility.DisplayCancelableProgressBar("Find Users Of This Asset", path, (float)i / guids.Length))
			{
				EditorUtility.ClearProgressBar();
				return;
			}

			string[] deps = AssetDatabase.GetDependencies(path, true);
			for (int d = 0; d < deps.Length; d++)
			{
				if (deps[d] == targetPath)
				{
					hits.Add(path);
					Object obj = AssetDatabase.LoadMainAssetAtPath(path);
					Debug.Log("[FindUsers]   ↳ " + path, obj);
					break;
				}
			}
		}

		EditorUtility.ClearProgressBar();
		Debug.Log("[FindUsers] Done. " + hits.Count + " asset(s) reference " + targetPath + ".");
	}
}
