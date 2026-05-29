using System;

public class Person
{
	static public string GetName()
	{
		return "張";
	}
    static public string GetName(string title)
    {
        return title + "張";
    }
    static public string GetName(string title,string dept)
	{
		return title + dept + "張";
	}
	static public int GetNumber(int a)
	{
		return a;
	}
	static public float GetNumber(float a)
	{
		return a;
	}
}
