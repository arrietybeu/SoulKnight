using System.Collections;
using System.Collections.Generic;
using PlistCS;
using UnityEngine;

namespace UnityEditor.XCodeEditor
{
	public class XCPlist
	{
		private string plistPath;

		public XCPlist(string plistPath)
		{
			this.plistPath = plistPath;
		}

		public void Process(Hashtable plist)
		{
			if (plist == null || plist.Count == 0)
			{
				return;
			}
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Plist.readPlist(plistPath);
			foreach (DictionaryEntry item in plist)
			{
				object obj = PlistItem(item.Value);
				string text = item.Key.ToString();
				if (dictionary.ContainsKey(text))
				{
					if (dictionary[text].GetType() == typeof(List<object>) && obj.GetType() == typeof(List<object>))
					{
						((List<object>)dictionary[text]).AddRange((List<object>)obj);
						continue;
					}
					dictionary[text] = obj;
					Debug.LogWarningFormat("[XCPlist] overriding <color=\"red\">{0}</color>", text);
				}
				else
				{
					dictionary[text] = obj;
				}
			}
			Plist.writeXml(dictionary, plistPath);
		}

		public static Dictionary<string, object> HashtableToDictionary(Hashtable table)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (DictionaryEntry item in table)
			{
				dictionary.Add(item.Key.ToString(), PlistItem(item.Value));
			}
			return dictionary;
		}

		public static List<object> ArrayListToList(ArrayList array)
		{
			List<object> list = new List<object>();
			foreach (object item in array)
			{
				list.Add(PlistItem(item));
			}
			return list;
		}

		public static object PlistItem(object value)
		{
			if (value.GetType() == typeof(Hashtable))
			{
				return HashtableToDictionary((Hashtable)value);
			}
			if (value.GetType() == typeof(ArrayList))
			{
				return ArrayListToList((ArrayList)value);
			}
			return value;
		}
	}
}
