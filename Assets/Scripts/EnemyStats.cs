using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Enemy Stats", order = 1)]

public class EnemyStats : ScriptableObject
{
    public string EnemyType;
    public float hp;
    public float speed;
    public float damage;
}
