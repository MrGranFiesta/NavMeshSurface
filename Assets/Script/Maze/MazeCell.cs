using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeCell : MonoBehaviour
{
    public bool isVisited = false;
    public GameObject cellObj;
    public MazeCell(int x, int y, GameObject cellObj)
    {
        this.cellObj = cellObj;
    }

    public void RemoveWall(Dirrection direction)
    {
        Transform wall = cellObj.transform.Find(direction.ToString());
        if (wall != null)
        {
            wall.gameObject.SetActive(false);
        }
    }
}
