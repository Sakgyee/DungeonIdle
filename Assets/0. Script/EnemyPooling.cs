using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPooling : Singleton<EnemyPooling>
{
    private Queue<Enemy> pool = new Queue<Enemy>();
    public Enemy[] enemy;

    public void Clear()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            Destroy(pool.Dequeue().gameObject);
        }
        pool.Clear();
    }

    public void Push(Enemy e)
    {
        pool.Enqueue(e);
        e.gameObject.SetActive(false);
    }


    public Enemy Pop(EnemyType type)
    {
        Enemy e = null;
        if (pool.Count == 0)
        {
            int index = (int)type;
            e = Instantiate(
                    enemy[index], 
                    EnemySpawn.Instance.GetRandomPositionOutsideCollider(3f),
                    Quaternion.identity,
                    transform
                );

            Push(e);
        }       
        e = pool.Dequeue();
        e.transform.position = EnemySpawn.Instance.GetRandomPositionOutsideCollider(3f);
        e.isAttacking = false;

        e.Initialized();
        e.gameObject.SetActive(true);
        return e;
    }
}
