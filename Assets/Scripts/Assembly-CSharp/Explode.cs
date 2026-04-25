using Com.LuisPedroFonseca.ProCamera2D;
using UnityEngine;

public class Explode : MonoBehaviour, OffensiveInterface
{
	private Animator anim;

	public AudioClip big_clip;

	public AudioClip small_clip;

	public bool hit_player = true;

	public bool hit_enemy = true;

	public bool small;

	public int damage = 6;

	public GameObject buff_fire;

	public int fire_rate = 40;

	public GameObject smoke_object;

	private GameObject source_object;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
	}

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
		ExplodeStart();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.CompareTag("Body_E") && hit_enemy)
		{
			Vector2 value = other.transform.position - base.transform.position;
			float num = damage * 3;
			if (num > 30f)
			{
				num = 30f;
			}
			other.gameObject.GetComponent<RGEController>().GetForce(value, num);
			other.gameObject.GetComponent<RGEController>().GetHurt(damage, source_object);
			if (other.gameObject.GetComponent<RGEController>().role_attribute.hp > 0)
			{
				int num2 = Random.Range(0, 100);
				if (num2 < fire_rate && other.transform.Find("buff_fire") == null)
				{
					GameObject gameObject = Object.Instantiate(buff_fire, other.transform.position, Quaternion.identity) as GameObject;
					gameObject.GetComponent<OffensiveInterface>().SetSourceObject(source_object);
					gameObject.name = "buff_fire";
					gameObject.transform.parent = other.transform;
				}
			}
			flag = true;
		}
		else if (other.gameObject.CompareTag("Body_P") && hit_player)
		{
			Vector2 value2 = other.transform.position - base.transform.position;
			other.gameObject.GetComponent<RGController>().GetForce(value2, damage * 3);
			if (RGGameProcess.GetInstance().buff_immune_fire)
			{
				other.gameObject.GetComponent<RGController>().GetHurt(damage / 4, source_object);
			}
			else
			{
				other.gameObject.GetComponent<RGController>().GetHurt(damage / 2, source_object);
				if (other.gameObject.GetComponent<RGController>().role_attribute.hp > 0)
				{
					int num3 = Random.Range(0, 100);
					if (num3 < fire_rate && other.transform.Find("buff_fire") == null)
					{
						GameObject gameObject2 = Object.Instantiate(buff_fire, other.transform.position, Quaternion.identity) as GameObject;
						gameObject2.GetComponent<BuffFire>().is_enemy = false;
						gameObject2.GetComponent<OffensiveInterface>().SetSourceObject(source_object);
						gameObject2.name = "buff_fire";
						gameObject2.transform.parent = other.transform;
					}
				}
			}
			flag = true;
		}
		else if (other.gameObject.CompareTag("Pet") && hit_player)
		{
			Vector2 value3 = other.transform.position - base.transform.position;
			other.gameObject.GetComponent<RGPetController>().GetForce(value3, damage * 3);
			if (RGGameProcess.GetInstance().buff_immune_fire)
			{
				other.gameObject.GetComponent<RGPetController>().GetHurt(damage / 4);
			}
			else
			{
				other.gameObject.GetComponent<RGPetController>().GetHurt(damage / 2);
			}
			flag = true;
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, source_object);
			flag = true;
		}
		if (!flag)
		{
		}
	}

	public void ExplodeStart()
	{
		if (small)
		{
			anim.SetTrigger("explode_small");
			ProCamera2DShake.Instance.ShakeUsingPreset("s_shake");
			RGMusicManager.GetInstance().PlayEffect(small_clip);
		}
		else
		{
			anim.SetTrigger("explode");
			ProCamera2DShake.Instance.ShakeUsingPreset("m_shake");
			RGMusicManager.GetInstance().PlayEffect(big_clip);
		}
		GameObject gameObject = Object.Instantiate(smoke_object, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.SetParent(RGGameManager.GetInstance().temp_objects_parent);
		Object.Destroy(base.gameObject, 1.5f);
	}
}
