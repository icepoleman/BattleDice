using DG.Tweening;
using UnityEngine;

public class H_WordBubble : MonoBehaviour
{
    [SerializeField] private GameObject wordBubblePrefab;
    [Min(0f)] [SerializeField] private float spawnRadius;
    [Min(0f)] [SerializeField] private float minSpawnRadius;
    [SerializeField] private float minAngle;
    [SerializeField] private float maxAngle;

    private void OnEnable()
    {
        EventCenter.AddListener(AdvEvent.EVENT_SPAWN_WORD_BUBBLE, OnSpawnWordBubble);
    }

    private void OnDisable()
    {
        EventCenter.RemoveListener(AdvEvent.EVENT_SPAWN_WORD_BUBBLE, OnSpawnWordBubble);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnWordBubble();
        }
    }

    private void OnSpawnWordBubble(object[] args)
    {
        SpawnWordBubble();
    }

    public void SpawnWordBubble()
    {
        if (spawnRadius <= minSpawnRadius)
        {
            return;
        }

        if (wordBubblePrefab == null)
        {
            Debug.LogError("Word bubble prefab is not assigned.", this);
            return;
        }

        GameObject wordBubble = Instantiate(wordBubblePrefab, transform, false);
        float spawnAngle = Random.Range(0f, Mathf.PI * 2f);
        float spawnDistance = Mathf.Sqrt(Random.Range(
            minSpawnRadius * minSpawnRadius,
            spawnRadius * spawnRadius));
        Vector2 spawnOffset = new Vector2(
            Mathf.Cos(spawnAngle),
            Mathf.Sin(spawnAngle)) * spawnDistance;
        wordBubble.transform.localPosition = new Vector3(spawnOffset.x, spawnOffset.y, 0f);
        float angle = Random.Range(minAngle, maxAngle);
        wordBubble.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        wordBubble.transform.localScale = Vector3.zero;
        wordBubble.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        Destroy(wordBubble, 0.5f);
    }
}
