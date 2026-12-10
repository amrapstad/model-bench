using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyEntry
{
    public string id;
    public int hp;
    public int damage;
}

public class EnemyTable : ScriptableObject
{
    public List<EnemyEntry> entries = new List<EnemyEntry>();
}
