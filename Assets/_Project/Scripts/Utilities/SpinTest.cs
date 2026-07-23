using UnityEngine;

public class SpinTest : MonoBehaviour
{
    [SerializeField] private float _spinSpeed = 90f;

    private void Update()
    {
        transform.Rotate(Vector3.up, _spinSpeed * Time.deltaTime);
    }
}
