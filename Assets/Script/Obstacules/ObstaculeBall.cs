using UnityEngine;
using UnityEngine.SceneManagement;

public class ObstaculeBall : MonoBehaviour
{
    public float amplitud = 5f; // Distancia del movimiento
    public float velocidad = 2f;
    public DirectionBall direction = DirectionBall.Right;
    private Vector3 posicionInicial;
    
    // Start is called before the first frame update
    void Start()
    {
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float newPosX = posicionInicial.x + Mathf.Sin(Time.time * velocidad) * amplitud * ApplyDirection();
        transform.position = new Vector3(newPosX, transform.position.y, transform.position.z);
    }

    private int ApplyDirection() {
        if (direction == DirectionBall.Right) {
            return -1;
        } else
        {
            return 1;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
