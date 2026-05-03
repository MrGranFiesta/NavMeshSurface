using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TwoPhaseManager : MonoBehaviour
{
    public GameObject[] KillEnemy;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Winner");

            foreach(var enemy in KillEnemy)
            {
                Destroy(enemy.gameObject);
            }
        }
        SceneManager.LoadScene("Victory");
    }
}
