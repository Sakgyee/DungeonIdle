using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FindEnemy : MonoBehaviour
{
    public float moveSpeed = 3f;
    public Animator ani;
    private Transform nearestEnemy;
    private Vector3 moveDirection;

    void Update()
    {
        FindNearestEnemy();

        if (nearestEnemy != null)
        {
            // 가장 가까운 적으로 이동
            moveDirection = (nearestEnemy.position - transform.position).normalized;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;

            // 이동 방향에 따른 애니메이션 설정
            UpdateAnimation(moveDirection);
        }
        else
        {
            // 적이 없을 때 애니메이션 초기화
            ResetAnimation();
        }
    }

    void FindNearestEnemy()
    {
        // 모든 적 오브젝트 찾기 (Enemy, MidBoss, Boss 태그)
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] midBosses = GameObject.FindGameObjectsWithTag("MidBoss");
        GameObject[] bosses = GameObject.FindGameObjectsWithTag("Boss");

        // 모든 적을 하나의 배열로 합치기
        List<GameObject> allEnemies = new List<GameObject>();
        allEnemies.AddRange(enemies);
        allEnemies.AddRange(midBosses);
        allEnemies.AddRange(bosses);

        float shortestDistance = Mathf.Infinity;
        nearestEnemy = null;

        // 가장 가까운 적 찾기
        foreach (GameObject enemy in allEnemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);

            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy.transform;
            }
        }
    }

    void UpdateAnimation(Vector3 direction)
    {
        // 애니메이터 파라미터 초기화
        ani.SetBool("IdleMove", false);
        ani.SetBool("RightMove", false);
        ani.SetBool("LeftMove", false);
        ani.SetBool("UpMove", false);
        ani.SetBool("DownMove", false);

        // x축 이동이 더 큰 경우 (좌우 이동)
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                ani.SetBool("RightMove", true);
            }
            else
            {
                ani.SetBool("LeftMove", true);
            }
        }
        // y축 이동이 더 큰 경우 (상하 이동)
        else
        {
            if (direction.y > 0)
            {
                ani.SetBool("UpMove", true);
            }
            else
            {
                ani.SetBool("DownMove", true);
            }
        }
    }

    void ResetAnimation()
    {
        // 모든 이동 애니메이션 비활성화
        ani.SetBool("RightMove", false);
        ani.SetBool("LeftMove", false);
        ani.SetBool("UpMove", false);
        ani.SetBool("DownMove", false);

        ani.SetBool("IdleMove", true);
    }
}