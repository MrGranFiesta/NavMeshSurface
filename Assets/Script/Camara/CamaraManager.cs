using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CamaraManager : MonoBehaviour
{
    [SerializeField] private GameObject player;

    private void Update()
    {
        gameObject.transform.position = new Vector3(
            player.transform.position.x,
            gameObject.transform.position.y,
            player.transform.position.z
        );
    }
}
