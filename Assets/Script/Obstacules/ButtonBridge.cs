using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class ButtonBridge : MonoBehaviour
{
    public GameObject bridge;
    public NavMeshSurface navMesh;

    // Start is called before the first frame update
    void Start()
    {
        bridge.SetActive(false);
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bridge.SetActive(true);
            navMesh.BuildNavMesh();
        }
    }
}
