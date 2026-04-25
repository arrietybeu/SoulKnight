using System.Xml;
using UnityEngine;

public class ChestXmlReader : MonoBehaviour
{
	private static XmlDocument xml_document;

	private static ChestXmlReader instance;

	private void Start()
	{
	}

	public static ChestXmlReader GetInstance()
	{
		if (instance == null)
		{
			instance = (ChestXmlReader)Object.FindObjectOfType(typeof(ChestXmlReader));
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				TextAsset textAsset = (TextAsset)Resources.Load("chest_data", typeof(TextAsset));
				xml_document = new XmlDocument();
				xml_document.LoadXml(textAsset.text);
			}
			else
			{
				string xml = Resources.Load("chest_data").ToString();
				xml_document = new XmlDocument();
				xml_document.LoadXml(xml);
			}
		}
		return instance;
	}

	public ChestInfo GetChestInfo(int chest_level)
	{
		XmlElement xmlElement = null;
		xmlElement = (XmlElement)xml_document.SelectSingleNode("/chest_list/chest_info[@level='" + chest_level + "']");
		XmlNodeList childNodes = xmlElement.ChildNodes.Item(0).ChildNodes;
		string[] array = new string[childNodes.Count];
		int[] array2 = new int[childNodes.Count];
		for (int i = 0; i < childNodes.Count; i++)
		{
			XmlNodeList childNodes2 = childNodes.Item(i).ChildNodes;
			array[i] = childNodes2.Item(0).InnerText;
			array2[i] = int.Parse(childNodes2.Item(1).InnerText);
		}
		return new ChestInfo(array, array2);
	}
}
