using System.Collections;
using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UILoading : MonoBehaviour
{
	private Animator canvas_anim;

	private string target_scene_name = "HeroRoom";

	private AsyncOperation async;

	private void Awake()
	{
		canvas_anim = GameObject.Find("/Canvas_Loading").GetComponent<Animator>();
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().this_index != 0)
		{
			target_scene_name = "Scene_Game";
		}
		int num = 0;
		if (AddBuff())
		{
			canvas_anim.SetBool("show", true);
		}
		else
		{
			num = Random.Range(1, 8);
			Invoke("StartLoad", 1.5f);
		}
		GameObject.Find("/Canvas_Loading/Tip").GetComponent<Text>().text = ScriptLocalization.Get("I_tip_" + string.Format("{0:D2}", num));
	}

	public void StartLoad()
	{
		StartCoroutine(LoadScene());
	}

	private IEnumerator LoadScene()
	{
		yield return new WaitForEndOfFrame();
		async = SceneManager.LoadSceneAsync(target_scene_name);
		yield return async;
	}

	private bool AddBuff()
	{
		if (RGGameProcess.GetInstance().buff_count < 5)
		{
			int this_index = RGGameProcess.GetInstance().this_index;
			if (this_index == 2 || this_index == 4 || this_index == 6 || this_index == 9 || this_index == 11)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
