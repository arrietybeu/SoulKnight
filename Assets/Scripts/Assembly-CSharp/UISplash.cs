using UnityEngine;
using UnityEngine.SceneManagement;

public class UISplash : MonoBehaviour
{
	private void Start()
	{
		Invoke("NextScene", 2f);
	}

	private void NextScene()
	{
		SceneManager.LoadScene("Title");
	}
}
