using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Enemy")]
public class Monster : ScriptableObject
{
    public int health = 10;
    public float timeBetweenStages = 30f;
    public float attackDrainRate = 2f;
    public Sprite[] spriteStages;
    public Vector2[] positionStages;
    public Vector2[] scaleStages;
}
