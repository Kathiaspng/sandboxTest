using UnityEngine;

public class ToggleCamera : MonoBehaviour

{
    public Camera camera1;
    public Camera camera2;

    private void Start()
    {
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            camera1.gameObject.SetActive(false);
            camera2.gameObject.SetActive(true);

        }
    }
}