using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Susi4.Libraries;

public class EZini : Dictionary<string, IniSection>
{
	private List<string> newIniContent = new List<string>();

	private string[] oldInilines = new string[0];

	private int EmptyLineCount;

	private string[] newKeys = new string[0];

	private string _FileName;

	private Mutex hMutex = new Mutex();

	public string FileName
	{
		get
		{
			return _FileName;
		}
		set
		{
			_FileName = value;
		}
	}

	public EZini(string file)
	{
		_FileName = file;
	}

	private string Add(string line)
	{
		line = GetSectionName(line);
		Add(line, new IniSection());
		return line;
	}

	private string GetSectionName(string line)
	{
		line = line.TrimStart(new char[1] { '[' });
		line = line.TrimEnd(new char[1] { ']' });
		return line;
	}

	private bool IsComment(string line)
	{
		if (line.StartsWith(";") || line.StartsWith("#"))
		{
			return true;
		}
		return false;
	}

	private bool IsSection(string line)
	{
		if (line.StartsWith("[") && line.EndsWith("]"))
		{
			return true;
		}
		return false;
	}

	private string[] GetSectionsNotExistInFile(string[] iniContent)
	{
		List<string> list = new List<string>();
		string[] sections = GetSections();
		foreach (string text in sections)
		{
			bool flag = false;
			foreach (string line in iniContent)
			{
				if (IsSection(line) && GetSectionName(line) == text)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	private string[] GetKeysNotExistInFile(string currentSection, int startindex)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (!HasSection(currentSection))
		{
			return new string[0];
		}
		for (int i = startindex; i < oldInilines.Length; i++)
		{
			if (!IsComment(oldInilines[i]))
			{
				if (IsSection(oldInilines[i]))
				{
					break;
				}
				int length;
				if ((length = oldInilines[i].IndexOf('=')) != -1)
				{
					string item = oldInilines[i].Substring(0, length);
					list.Add(item);
				}
			}
		}
		string[] keys = base[currentSection].GetKeys();
		foreach (string text in keys)
		{
			bool flag = false;
			foreach (string item2 in list)
			{
				if (text == item2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(text);
			}
		}
		return list2.ToArray();
	}

	private void CreateIniFile()
	{
		if (!Exists())
		{
			File.Create(_FileName).Close();
		}
	}

	private string[] LoadIniFileToLines()
	{
		if (Exists())
		{
			StreamReader streamReader = new StreamReader(_FileName);
			string[] array = streamReader.ReadToEnd().Split(new char[1] { '\n' });
			streamReader.Close();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].TrimEnd(new char[1] { '\r' });
			}
			return array;
		}
		return new string[0];
	}

	private void AddNewLines()
	{
		for (int i = 0; i < EmptyLineCount; i++)
		{
			newIniContent.Add("");
		}
		EmptyLineCount = 0;
	}

	private void AddNewSections()
	{
		string[] sectionsNotExistInFile = GetSectionsNotExistInFile(oldInilines);
		if (sectionsNotExistInFile.Length != 0 && newIniContent.Count > 0 && newIniContent[newIniContent.Count - 1].Trim() != "")
		{
			newIniContent.Add("");
		}
		string[] array = sectionsNotExistInFile;
		foreach (string text in array)
		{
			newIniContent.Add($"[{text}]");
			foreach (string key in base[text].Keys)
			{
				newIniContent.Add($"{key}={base[text][key]}");
			}
			newIniContent.Add("");
		}
	}

	private void AddNewKeys(string currentSection)
	{
		if (newKeys.Length != 0)
		{
			string[] array = newKeys;
			foreach (string text in array)
			{
				newIniContent.Add($"{text}={base[currentSection][text]}");
			}
		}
	}

	private void WriteIniFile()
	{
		CreateIniFile();
		StreamWriter streamWriter = new StreamWriter(_FileName);
		streamWriter.Write(string.Join("\r\n", newIniContent.ToArray()));
		streamWriter.Close();
	}

	public bool Load()
	{
		if (!Exists())
		{
			return true;
		}
		string text = "";
		try
		{
			StreamReader streamReader = new StreamReader(_FileName);
			while (streamReader.Peek() != -1)
			{
				string text2 = streamReader.ReadLine().Trim();
				if (IsComment(text2) || text2.Length == 0)
				{
					continue;
				}
				if (IsSection(text2))
				{
					text = Add(text2);
					continue;
				}
				if (text.Length != 0)
				{
					base[text].Add(text2);
					continue;
				}
				throw new Exception("Ini file must start with a section.");
			}
			streamReader.Close();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool Save()
	{
		newKeys = new string[0];
		string text = "";
		try
		{
			hMutex.WaitOne();
			newIniContent.Clear();
			oldInilines = LoadIniFileToLines();
			for (int i = 0; i < oldInilines.Length; i++)
			{
				string text2 = oldInilines[i].Trim();
				string item = oldInilines[i];
				if (text2.Length == 0)
				{
					EmptyLineCount++;
					continue;
				}
				if (!IsComment(text2))
				{
					int length;
					if (IsSection(text2))
					{
						AddNewKeys(text);
						AddNewLines();
						text = GetSectionName(text2);
						newKeys = GetKeysNotExistInFile(text, i + 1);
					}
					else if ((length = text2.IndexOf('=')) != -1)
					{
						string text3 = text2.Substring(0, length);
						if (base[text].HasKey(text3))
						{
							item = $"{text3}={base[text][text3]}";
						}
						AddNewLines();
					}
				}
				newIniContent.Add(item);
			}
			AddNewKeys(text);
			AddNewLines();
			AddNewSections();
			WriteIniFile();
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			hMutex.ReleaseMutex();
		}
	}

	public bool Exists()
	{
		if (File.Exists(_FileName))
		{
			return true;
		}
		return false;
	}

	public bool DeleteFile()
	{
		try
		{
			File.Delete(_FileName);
			Clear();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool MoveFile(string path)
	{
		try
		{
			File.Move(_FileName, path);
			_FileName = path;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public string[] GetSections()
	{
		string[] array = new string[base.Count];
		int num = 0;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			array[num] = enumerator.Current.Key;
			num++;
		}
		return array;
	}

	public bool HasSection(string section)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Key == section)
				{
					return true;
				}
			}
		}
		return false;
	}
}
