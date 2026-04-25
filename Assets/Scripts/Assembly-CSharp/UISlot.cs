using UnityEngine;

public class UISlot : RGUIWindow
{
	private UISlotTap tap1;

	private UISlotTap tap2;

	private UISlotTap tap3;

	private int consume = 50;

	[HideInInspector]
	public int[] reslut = new int[3];

	public GameObject bullet_boom;

	private bool can_roll = true;

	private int rolled_count;

	public AudioClip levelup_clip;

	public AudioClip error_clip;

	public Sprite gems_icon;

	public Sprite gems_icon2;

	private void Awake()
	{
		tap1 = base.transform.Find("tap/tap1").GetComponent<UISlotTap>();
		tap2 = base.transform.Find("tap/tap2").GetComponent<UISlotTap>();
		tap3 = base.transform.Find("tap/tap3").GetComponent<UISlotTap>();
	}

	private void Start()
	{
		UICanvas.GetInstance().ShowGem();
	}

	private void Update()
	{
		if (awake)
		{
			if (Input.GetButtonDown("BtnL"))
			{
				CloseBtnClick();
			}
			if (Input.GetButtonDown("BtnR"))
			{
				RollBtnClick();
			}
		}
	}

	public void RollBtnClick()
	{
		if (!awake || !can_roll)
		{
			return;
		}
		if (RGSaveManager.GetInstance().ConsumeGem(consume))
		{
			UICanvas.GetInstance().UpdateGemText();
			RGMusicManager.GetInstance().PlayEffect(levelup_clip);
			tap1.StartRoll();
			Invoke("RollTap2", 0.3f);
			can_roll = false;
			rolled_count = 0;
			int num = Random.Range(0, 100);
			if (num < 10)
			{
				reslut[0] = 1;
			}
			else if (num < 40)
			{
				reslut[0] = 0;
			}
			else if (num < 50)
			{
				reslut[0] = 2;
			}
			else if (num < 65)
			{
				reslut[0] = 3;
			}
			else if (num < 80)
			{
				reslut[0] = 4;
			}
			else
			{
				reslut[0] = 5;
			}
			num = Random.Range(0, 100);
			if (num < 30)
			{
				reslut[1] = reslut[0];
				num = Random.Range(0, 100);
				if (num < 50)
				{
					reslut[2] = reslut[0];
				}
				else
				{
					reslut[2] = Random.Range(0, 6);
				}
			}
			else
			{
				reslut[1] = Random.Range(0, 6);
				reslut[2] = Random.Range(0, 6);
			}
		}
		else
		{
			RGGameManager.GetInstance().ShowUIWinowShop(this);
		}
	}

	private void RollTap2()
	{
		tap2.StartRoll();
		Invoke("RollTap3", 0.3f);
	}

	private void RollTap3()
	{
		tap3.StartRoll();
	}

	public void EndRoll()
	{
		rolled_count++;
		if (rolled_count == 3)
		{
			can_roll = true;
			if (reslut[0] == reslut[1] && reslut[0] == reslut[2])
			{
				if (reslut[0] == 0)
				{
					CreateExplode();
				}
				else if (reslut[0] == 1)
				{
					RGSaveManager.GetInstance().AddGem(1000);
					UICanvas.GetInstance().UpdateGemText();
					RGGameManager.GetInstance().ShowUIWinowObject(gems_icon2, "1000Gem");
				}
				else if (reslut[0] == 2)
				{
					RGSaveManager.GetInstance().AddGem(600);
					UICanvas.GetInstance().UpdateGemText();
					RGGameManager.GetInstance().ShowUIWinowObject(gems_icon2, "600Gem");
				}
				else if (reslut[0] == 3)
				{
					RGSaveManager.GetInstance().AddGem(300);
					UICanvas.GetInstance().UpdateGemText();
					RGGameManager.GetInstance().ShowUIWinowObject(gems_icon, "300Gem");
				}
				else if (reslut[0] == 4)
				{
					RGSaveManager.GetInstance().AddGem(200);
					UICanvas.GetInstance().UpdateGemText();
					RGGameManager.GetInstance().ShowUIWinowObject(gems_icon, "200Gem");
				}
				else if (reslut[0] == 5)
				{
					CreateCoin(new int[3] { 0, 0, 5 });
				}
				CloseBtnClick();
			}
			else
			{
				RGMusicManager.GetInstance().PlayEffect(error_clip);
			}
		}
		else
		{
			RGMusicManager.GetInstance().PlayEffect(10);
		}
	}

	public void CloseBtnClick()
	{
		if (can_roll)
		{
			UICanvas.GetInstance().HideGem();
			RGGameManager.GetInstance().HideTempUI();
			RGMusicManager.GetInstance().PlayEffect(8);
			awake = false;
		}
	}

	private void CreateExplode()
	{
		GameObject gameObject = Object.Instantiate(bullet_boom);
		gameObject.transform.position = RGGameManager.GetInstance().player.position;
		RGMusicManager.GetInstance().PlayEffect(error_clip);
	}

	private void CreateCoin(int[] value)
	{
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < value[i]; j++)
			{
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().coin[i]);
				gameObject.transform.position = RGGameManager.GetInstance().player.position;
				float x = Random.Range(-1f, 1f);
				float y = Random.Range(-1f, 1f);
				int num = Random.Range(5, 15);
				gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num);
			}
		}
	}
}
