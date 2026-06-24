using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace GS
{
    public class PlayerUIHudManager : MonoBehaviour
    {
        [SerializeField] UI_StatBar staminaBar;

        public void SetNewStaminaValue(int oldValue , int newValue)
        {
            staminaBar.SetStat(newValue);
        }
    }



}

