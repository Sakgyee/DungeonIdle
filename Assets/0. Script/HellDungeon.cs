using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HellDungeon : Singleton<HellDungeon>
{
    public GameObject checkImage;
    public GameObject noHellMoneyImage;

    int hellMoney = 500;
    public void DoubleCheck()
    {
        checkImage.SetActive(true);
    }

   public void GotoHellDungeon()
    {
        // 헬 재화 감소 시키기
        GameManager.Instance.GotoHellDungeon(hellMoney);
    }
    public void NoHellMoney()
    {
        StartCoroutine(NoHellMoneyImage());
    }
    IEnumerator NoHellMoneyImage()
    {
       noHellMoneyImage.SetActive(true);
       yield return new WaitForSeconds(1f);
        noHellMoneyImage.SetActive(false);
    }
    public void Cancel()
    {
        checkImage.SetActive(false);
    }


}
