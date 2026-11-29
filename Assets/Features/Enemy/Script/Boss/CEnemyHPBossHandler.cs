using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CEnemyHPBossHandler : CEnemyHPHandler
{

    protected override void SetFalse()
    {
        gameObject.SetActive(false);
        HP = MaxHP;

        CGameManager.Instance.Clear();
    }
}
