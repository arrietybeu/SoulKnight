using UnityEngine;

public class EnemyAI05 : RGEController
{
	public GameObject mineral_obj;

	public Sprite sprite_dead;

	public int mineral_count = 5;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
	}

	public override void Dead(GameObject source_object)
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		base.transform.Find("collider").gameObject.SetActive(false);
		body_render.sprite = sprite_dead;
		dead = true;
		if (base.transform.Find("buff_ele") != null)
		{
			Object.Destroy(base.transform.Find("buff_ele").gameObject);
		}
		if (base.transform.Find("buff_fire") != null)
		{
			Object.Destroy(base.transform.Find("buff_fire").gameObject);
		}
		if (base.transform.Find("buff_posion") != null)
		{
			Object.Destroy(base.transform.Find("buff_posion").gameObject);
		}
		if (base.transform.Find("buff_ice") != null)
		{
			base.transform.Find("buff_ice").GetComponent<BuffIce>().BuffEnd();
		}
		for (int i = 0; i < mineral_count; i++)
		{
			float x = Random.Range(-1f, 1f);
			float y = Random.Range(-1f, 1f);
			int num = Random.Range(5, 15);
			GameObject gameObject = Object.Instantiate(mineral_obj);
			gameObject.transform.position = base.transform.position;
			gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num);
		}
		RGMusicManager.GetInstance().PlayEffect(clip_dead);
	}

	public override void Dizzy(float value1)
	{
	}
}
