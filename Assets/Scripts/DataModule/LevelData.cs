using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelData
{
    public List<BottleData> B { get; set; }
}

[Serializable]
public class BottleData
{
    public int Id { get; set; }
    public Position P { get; set; }
    public List<Content> C { get; set; }
    public List<OBIMData> OBIM { get; set; }
    public int gid { get; set; }
}

[Serializable]
public class Position
{
    public float x { get; set; }
    public float y { get; set; }
    public float z { get; set; }

    public Vector3 GetPos()
    {
        return new Vector3((x - 485)/150*4.5f, (y-658)/329*11.5f, z);
    }
}

[Serializable]
public class Content
{
    public LP LP { get; set; }
    public BIM BIM { get; set; }
}

[Serializable]
public class LP
{
    public float x { get; set; }
    public float y { get; set; }
    public float z { get; set; }
}

[Serializable]
public class BIM
{
    public int Id { get; set; }
    public int CI { get; set; }
    public bool V { get; set; }
}

[Serializable]
public class OBIMData
{
    public int Id { get; set; }
    public int CI { get; set; }
    public ObjData Obj { get; set; }
}

[Serializable]
public class ObjData
{
    public int Id { get; set; }
    public int TA { get; set; }
    public int CI { get; set; }
    public int Num { get; set; }
}
