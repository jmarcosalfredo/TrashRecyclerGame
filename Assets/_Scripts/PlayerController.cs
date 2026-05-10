using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// Controla as entradas da máquina recicladora, representadas por MachineInput.
/// No Start(), inicializa cada entrada buscando seus Collider2D automaticamente se não configurados,
/// e valida referências de indicadores para evitar conflitos com o SpriteRenderer.
/// No Update(), Space muda o TrashType da entrada ativa e Tab alterna entre as entradas.
/// Expõe TryGetInputTypeByCollider para que TrashItem identifique qual entrada foi atingida.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [System.Serializable]
    public class MachineInput
    {
        public string name;
        public TrashType currentType;
        public Collider2D inputCollider;
        public SpriteRenderer inputSprite;
        public SpriteRenderer typeSymbol;
        public GameObject activeIndicator;
    }

    [Header("Configuração das Entradas")]
    public MachineInput[] machineInputs;
    private int activeInputIndex = 0;

    [Header("Configuração Geral")]
    private int totalTypes;
    public Color[] typeColors;
    public Sprite[] typeSymbolSprites;
    public Text currentTypeLabel;

    void Start()
    {
        totalTypes = System.Enum.GetNames(typeof(TrashType)).Length;

        foreach (var input in machineInputs)
        {
            input.currentType = TrashType.Papel;

            if (input.inputCollider == null && input.inputSprite != null)
            {
                input.inputCollider = input.inputSprite.GetComponent<Collider2D>();
                if (input.inputCollider == null)
                    input.inputCollider = input.inputSprite.GetComponentInParent<Collider2D>();
                if (input.inputCollider == null)
                    input.inputCollider = input.inputSprite.GetComponentInChildren<Collider2D>(true);
            }

            if (HasUnsafeIndicatorReference(input))
                input.activeIndicator = null;
        }

        UpdateAllAppearances();
        SelectActiveInput(0);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            ChangeActiveInputType();

        if (Keyboard.current.tabKey.wasPressedThisFrame)
            SwitchActiveInput();
    }

    void ChangeActiveInputType()
    {
        MachineInput activeInput = machineInputs[activeInputIndex];
        activeInput.currentType = (TrashType)(((int)activeInput.currentType + 1) % totalTypes);
        UpdateAppearance(activeInput);
    }

    void SwitchActiveInput()
    {
        activeInputIndex = (activeInputIndex + 1) % machineInputs.Length;
        SelectActiveInput(activeInputIndex);
    }
    
    void SelectActiveInput(int index)
    {
        activeInputIndex = index;
        for (int i = 0; i < machineInputs.Length; i++)
        {
            if (machineInputs[i].activeIndicator != null)
                machineInputs[i].activeIndicator.SetActive(i == activeInputIndex);
        }
        UpdateAllAppearances();
    }

    bool HasUnsafeIndicatorReference(MachineInput input)
    {
        if (input == null || input.activeIndicator == null || input.inputSprite == null)
        {
            return false;
        }

        Transform indicatorTransform = input.activeIndicator.transform;
        Transform spriteTransform = input.inputSprite.transform;

        return indicatorTransform == spriteTransform
               || indicatorTransform.IsChildOf(spriteTransform)
               || spriteTransform.IsChildOf(indicatorTransform);
    }

    void UpdateAllAppearances()
    {
        foreach (var input in machineInputs)
        {
            UpdateAppearance(input);
        }
    }

    void UpdateAppearance(MachineInput input)
    {
        if (input.inputSprite != null && typeColors != null && typeColors.Length == totalTypes)
        {
            Color newColor = typeColors[(int)input.currentType];
            Color currentColor = input.inputSprite.color;

            if (newColor.a <= 0.01f)
            {
                newColor.a = currentColor.a > 0.01f ? currentColor.a : 1f;
            }

            input.inputSprite.color = newColor;
        }

        if (input.typeSymbol != null && typeSymbolSprites != null && typeSymbolSprites.Length == totalTypes)
        {
            input.typeSymbol.sprite = typeSymbolSprites[(int)input.currentType];
        }

        if (currentTypeLabel != null)
        {
            currentTypeLabel.text = $"Esquerda: {machineInputs[0].currentType} | Direita: {machineInputs[1].currentType}\nControlando: {(activeInputIndex == 0 ? "Esquerda" : "Direita")}";
        }
    }

    public TrashType GetInputType(SpriteRenderer spriteOfInput)
    {
        foreach (var input in machineInputs)
        {
            if (input.inputSprite == spriteOfInput)
                return input.currentType;
        }
        return TrashType.Papel;
    }

    public bool TryGetInputTypeByCollider(Collider2D collider, out TrashType type)
    {
        type = TrashType.Papel;
        if (collider == null) return false;

        Transform colliderTransform = collider.transform;

        foreach (var input in machineInputs)
        {
            if (input.inputCollider == null) continue;

            Transform inputColliderTransform = input.inputCollider.transform;
            bool sameTransform = colliderTransform == inputColliderTransform;
            bool colliderIsUnderInput = colliderTransform.IsChildOf(inputColliderTransform);
            bool inputIsUnderCollider = inputColliderTransform.IsChildOf(colliderTransform);

            if (sameTransform || colliderIsUnderInput || inputIsUnderCollider)
            {
                type = input.currentType;
                return true;
            }
        }

        foreach (var input in machineInputs)
        {
            if (input.inputSprite == null) continue;

            Transform spriteTransform = input.inputSprite.transform;
            bool sameTransform = colliderTransform == spriteTransform;
            bool colliderIsUnderSprite = colliderTransform.IsChildOf(spriteTransform);
            bool spriteIsUnderCollider = spriteTransform.IsChildOf(colliderTransform);

            if (sameTransform || colliderIsUnderSprite || spriteIsUnderCollider)
            {
                type = input.currentType;
                return true;
            }
        }

        return false;
    }
}
