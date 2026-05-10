using UnityEngine;

/// <summary>
/// Representa um item de lixo na esteira.
/// Move-se para baixo a cada frame. Se sair da tela sem ser coletado, penaliza o jogador e se destrói.
/// Ao colidir com uma zona de entrada do PlayerController, compara o próprio TrashType com o tipo
/// configurado na entrada: acerto adiciona pontos, erro subtrai.
/// </summary>
public class TrashItem : MonoBehaviour
{
    [Header("Status do Lixo")]
    public TrashType trashType;
    public float speed = 2.5f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            if (gameManager != null) gameManager.LoseScore(5);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogWarning("[TrashItem] GameManager não encontrado.");
            return;
        }

        if (!player.TryGetInputTypeByCollider(other, out TrashType machineType))
            return;

        if (trashType == machineType)
        {
            Debug.Log("ACERTOU! Tipo: " + trashType);
            gameManager.AddScore(10);
        }
        else
        {
            Debug.Log("ERROU! Lixo era " + trashType + ", máquina era " + machineType);
            gameManager.LoseScore(5);
        }

        Destroy(gameObject);
    }
}


