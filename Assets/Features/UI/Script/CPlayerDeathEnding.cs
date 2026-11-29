using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPlayerDeathEnding : MonoBehaviour
{
    [SerializeField] CPlayerHPHandler _playerHP;

    void Start()
    {
        _playerHP.OnDeath += DeathEnding;
    }

    private void DeathEnding()
    {

    }
    void Update()
    {
        
    }
}
