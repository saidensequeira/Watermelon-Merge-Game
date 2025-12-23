using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject fruitPrefab;

    void Update()
    {
        // 1. Get mouse position and set Z to 0 so it's in front of the camera
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f; // Distance from camera
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        // 2. Move spawner but keep its height (Y) fixed at 4
        transform.position = new Vector3(worldPos.x, 4f, 0);

        // 3. Drop fruit on click
        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(fruitPrefab, transform.position, Quaternion.identity);
        }
    }
}
