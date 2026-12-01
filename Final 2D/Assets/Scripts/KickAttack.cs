using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _timer;

    private void OnEnable()
    {
        _timer = _lifetime;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Kickable item = other.GetComponent<Kickable>();

        if (item != null)
        {
            Debug.Log("Item kicked!");
            item.Kick(_kickAmount);
        }
    }
}