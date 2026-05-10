using System.Collections;
using UnityEngine;

/// <summary>
/// Responsável por spawnar lixo periodicamente na cena.
/// No Start(), inicia a Coroutine SpawnLoop que aguarda startDelay e depois
/// spawna um TrashItem a cada spawnInterval indefinidamente.
/// Cada spawn sorteia um TrashType aleatório, aplica ao TrashItem instanciado
/// e atualiza o sprite do SpriteRenderer conforme o array trashSprites.
/// </summary>
public class TrashSpawner : MonoBehaviour
{
    [Header("Configuração do Spawn")]
    public TrashItem trashPrefab;
    public float startDelay = 2.0f;
    public float spawnInterval = 3.0f;

    [Header("Configuração do Lixo")]
    public Sprite[] trashSprites;

    void Start() => StartCoroutine(SpawnLoop());

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(startDelay);
        while (true)
        {
            SpawnTrash();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnTrash()
    {
        TrashItem trashItem = Instantiate(trashPrefab, transform.position, Quaternion.identity);

        int randomTypeIndex = Random.Range(0, System.Enum.GetNames(typeof(TrashType)).Length);
        trashItem.trashType = (TrashType)randomTypeIndex;

        SpriteRenderer sr = trashItem.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = trashItem.GetComponentInChildren<SpriteRenderer>(true);

        if (sr != null && trashSprites.Length > 0)
            sr.sprite = trashSprites[randomTypeIndex];
    }
}
