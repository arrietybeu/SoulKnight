using System.Collections.Generic;
using UnityEngine;

public class BulletThunder : MonoBehaviour
{
	public AudioClip audio_clip;

	public GameObject thunder;

	public bool intensify;

	public GameObject buff_ele;

	private int dizzy_rate = 50;

	private int count;

	private int atk = 5;

	private Transform last_target;

	private List<Transform> has_hit_list;

	public GameObject source_object;

	private void Start()
	{
		Object.Destroy(base.gameObject, 5f);
	}

	private void Update()
	{
	}

	public void FindNextTarget()
	{
		bool flag = false;
		Transform transform = base.transform;
		float num = 100f;
		RaycastHit2D[] array = Physics2D.CircleCastAll(last_target.position, 10f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (array.Length > 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				float num2 = Vector2.Distance(array[i].transform.position, base.transform.position);
				Vector2 vector = base.transform.position;
				Vector2 vector2 = array[i].transform.position;
				vector.y += 0.5f;
				vector2.y += 0.5f;
				if (!(num2 < num))
				{
					continue;
				}
				bool flag2 = false;
				for (int j = 0; j < has_hit_list.Count; j++)
				{
					if (has_hit_list[j] == array[i].transform)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					num = num2;
					transform = array[i].transform;
					flag = true;
				}
			}
		}
		if (flag && count < 4)
		{
			count++;
			float y = Vector2.Distance(transform.position, last_target.position) * 0.25f;
			float num3 = Vector2.Angle(Vector2.right, transform.position - last_target.position);
			if (transform.position.y < last_target.position.y)
			{
				num3 = 360f - num3;
			}
			num3 += 90f;
			GameObject gameObject = Object.Instantiate(thunder);
			gameObject.transform.position = transform.position;
			gameObject.transform.parent = base.transform;
			gameObject.transform.Find("img").localScale = new Vector3(1f, y, 1f);
			Vector3 eulerAngles = gameObject.transform.eulerAngles;
			eulerAngles.z = num3;
			gameObject.transform.eulerAngles = eulerAngles;
			last_target = transform;
			has_hit_list.Add(last_target);
			last_target.GetComponent<RGEController>().GetHurt(atk + count, source_object);
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			if (last_target.GetComponent<RGEController>().role_attribute.hp > 0)
			{
				int num4 = Random.Range(0, 100);
				if (num4 < dizzy_rate && last_target.Find("buff_ele") == null)
				{
					GameObject gameObject2 = Object.Instantiate(buff_ele, last_target.position, Quaternion.identity) as GameObject;
					gameObject2.name = "buff_ele";
					gameObject2.transform.parent = last_target;
				}
			}
			Invoke("FindNextTarget", 0.15f);
		}
		else if (count == 0)
		{
			last_target.GetComponent<RGEController>().GetHurt(atk, source_object);
			if (last_target.GetComponent<RGEController>().role_attribute.hp > 0 && last_target.Find("buff_ele") == null)
			{
				GameObject gameObject3 = Object.Instantiate(buff_ele, last_target.position, Quaternion.identity) as GameObject;
				gameObject3.name = "buff_ele";
				gameObject3.transform.parent = last_target;
			}
		}
	}

	public void StartThunder(bool value1, Transform value2, int value3)
	{
		intensify = value1;
		has_hit_list = new List<Transform>();
		last_target = value2;
		atk = value3;
		if (intensify)
		{
			dizzy_rate = 70;
			atk += 2;
		}
		GameObject gameObject = Object.Instantiate(thunder);
		gameObject.transform.position = last_target.position;
		gameObject.transform.parent = base.transform;
		last_target.GetComponent<RGEController>().GetHurt(atk, source_object);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		if (last_target.GetComponent<RGEController>().role_attribute.hp > 0)
		{
			int num = Random.Range(0, 100);
			if (num < dizzy_rate && last_target.Find("buff_ele") == null)
			{
				GameObject gameObject2 = Object.Instantiate(buff_ele, last_target.position, Quaternion.identity) as GameObject;
				gameObject2.name = "buff_ele";
				gameObject2.transform.parent = last_target;
			}
		}
		has_hit_list.Add(last_target);
		Invoke("FindNextTarget", 0.15f);
	}
}
