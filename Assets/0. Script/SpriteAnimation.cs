using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimation : MonoBehaviour
{
    SpriteRenderer sr;
    List<Sprite> spriteList = new List<Sprite>();

    float timer;
    float delay;

    int aniIndex = 0;
    bool loop = true;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (spriteList == null || spriteList.Count == 0)
            return;

        timer += Time.deltaTime;
        if (timer >= delay)
        {
            timer = 0;
            sr.sprite = spriteList[aniIndex];

            aniIndex++;

            if (aniIndex >= spriteList.Count)
            {
                if (loop)
                {
                    aniIndex = 0;
                }
                else
                {
                    aniIndex = spriteList.Count - 1; // 마지막 프레임으로 유지
                }
            }
        }
    }

    public void SetSprite(List<Sprite> sprites, float delay)
    {
        timer = 0;
        spriteList = sprites.ToList();
        this.delay = delay;
        aniIndex = 0; // aniIndex 초기화
        if (spriteList.Count > 0)
        {
            sr.sprite = spriteList[0];
        }
    }

    public void SetSprite(List<Sprite> sprites, float delay, bool loop)
    {
        timer = 0;
        spriteList = sprites.ToList();
        this.delay = delay;
        this.loop = loop;
        aniIndex = 0; // aniIndex 초기화
        if (spriteList.Count > 0)
        {
            sr.sprite = spriteList[0];
        }
    }
}