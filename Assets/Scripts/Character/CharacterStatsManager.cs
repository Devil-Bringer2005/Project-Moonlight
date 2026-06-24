using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GS
{
    public class CharacterStatsManager : MonoBehaviour
    {
        
        public int CalculateStaminaBasedOnEnduranceLevel(int endurance)
        {
            float stamina = 0;

            // Create an equation for how you want your stamina to be calculated 

            stamina = endurance * 10;

            return Mathf.RoundToInt(stamina);   
        }
    }



}

