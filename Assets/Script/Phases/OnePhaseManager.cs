using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnePhaseManager : MonoBehaviour
{
    public GameObject[] obstaculesDesactive;
    public GameObject[] enemyActive;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.transform.CompareTag("Player"))
        {
            return;
        }
        foreach (var obs in obstaculesDesactive) {
            obs.SetActive(false);
        }

        foreach (var enemy in enemyActive)
        {
            enemy.SetActive(true);
        }
    }
}
