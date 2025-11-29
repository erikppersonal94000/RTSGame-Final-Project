using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Unit : MonoBehaviour
{
    void Start()
    {
        if (UnitSelectionManager.Instance != null)
        {
            UnitSelectionManager.Instance.allUnitsList.Add(gameObject);
        }
        else
        {
            Debug.LogWarning("UnitSelectionManager.Instance is null in Unit.Start()");
        }
    }
}