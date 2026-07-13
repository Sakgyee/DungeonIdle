using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : Enemy
{
    void Start()
    {
        Initialized();
    }

    protected override void Update()
    {
        base.Update();
    }

    // 초기화 함수
    public override void Initialized()
    {
        data.hp = data.GetHP();
        data.atkDamage = data.GetDamage();
        data.attackInterval = 4.0f;
        data.speed = 2.0f;
        data.atkRange = 0.3f;

        sa.SetSprite(moveSprite, 0.3f);
    }
}
