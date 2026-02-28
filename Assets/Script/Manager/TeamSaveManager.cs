using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamSaveManager : MonoBehaviour
{
    public static TeamSaveManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int currentTeamIndex = 1;
}
