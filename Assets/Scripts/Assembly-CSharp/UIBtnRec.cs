using UnityEngine;

public class UIBtnRec : MonoBehaviour
{
	private Animator anim;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
	}

	private void Start()
	{
		if (Singleton<RecordingManager>.Inst.status == RecordingManager.Status.Recording)
		{
			anim.SetBool("rec_ing", true);
		}
	}

	public void OnBtnClick()
	{
		if (anim.GetBool("rec_ing"))
		{
			anim.SetBool("rec_ing", false);
			Singleton<RecordingManager>.Inst.StopRecording();
		}
		else if (Singleton<RecordingManager>.Inst.status == RecordingManager.Status.Ready)
		{
			anim.SetBool("rec_ing", true);
			Singleton<RecordingManager>.Inst.StartRecording();
			UICanvas.GetInstance().HideWindowPause();
		}
		else
		{
			Debug.Log("not_ready" + Singleton<RecordingManager>.Inst.status);
		}
	}

	public void ShowBtn()
	{
		if (Singleton<RecordingManager>.Inst.status == RecordingManager.Status.Ready)
		{
			anim.SetBool("show", true);
		}
	}

	public void HideBtn()
	{
		anim.SetBool("show", false);
	}
}
