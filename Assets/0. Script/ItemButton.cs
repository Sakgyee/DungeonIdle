using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    public Button button;      // 버튼 컴포넌트
    public Image iconImage;    // 버튼 안에 들어갈 아이콘 이미지

    public Color ownedColor = Color.white;
    public Color notOwnedColor = Color.black;

    private int itemIdx;
    private bool isWeapon;

    // 초기화
    public void Init(int idx, bool isWeapon)
    {
        itemIdx = idx;
        this.isWeapon = isWeapon;
        Refresh();
    }

    // JSON 데이터를 기반으로 상태 갱신
    public void Refresh()
    {
        if (isWeapon)
        {
            var data = ItemData.Instance.weaponjsonData.weapons[itemIdx];
            UpdateState(data.isOwned);
        }
        else
        {
            var data = ItemData.Instance.equipjsonData.equipMent[itemIdx];
            UpdateState(data.isOwned);
        }
    }

    private void UpdateState(bool isOwned)
    {
        button.interactable = isOwned;
        iconImage.color = isOwned ? ownedColor : notOwnedColor;
    }
}
