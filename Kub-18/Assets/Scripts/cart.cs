using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Cart : MonoBehaviour
{
    public TMP_Text typeCard;
    public Image image;
    public TMP_Text title;
    public TMP_Text noise;
    public TMP_Text desc;
    public TMP_Text clear;
    public TMP_Text hypothesis;
    public TMP_Text price;
    public Button buyButton;
    public ShrinkBar shrinkBar;
    public GameObject timerVisual;
    public float timer = 20f;
    public string type;
    public bool Bought { get; private set; }
    public int Direction { get; private set; } = -1;
    public WitheesCards Data { get { return data; } }

    [Header("Наборы спрайтов кнопок по типам")]
    public ButtonStateSpriteSet EmoSprites = new ButtonStateSpriteSet();
    public ButtonStateSpriteSet SemSprites = new ButtonStateSpriteSet();
    public ButtonStateSpriteSet ProcSprites = new ButtonStateSpriteSet();
    public ButtonStateSpriteSet EpiSprites = new ButtonStateSpriteSet();

    private WitheesCards data;
    private Transform storage;
    private ClueDirector director;
    public GameObject BlefButton;
    public Image oval; 
    public Sprite emoBar;
    public Sprite epiBar;
    public Sprite semBar;
    public Sprite procBar;
    public Image bar;
    void Awake()
    {
        if (hypothesis != null) hypothesis.gameObject.SetActive(false);
        if (buyButton != null) buyButton.onClick.AddListener(Buy);
    }

    void Start()
    {
        SetVisualByType();
    }

    void Update()
    {
        if (Bought) return;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            Destroy(gameObject);
        }
    }

    public void Init(Transform storageContainer, ClueDirector clueDirector)
    {
        storage = storageContainer;
        director = clueDirector;
    }

    public void SetLife(float seconds)
    {
        timer = seconds;
        if (shrinkBar != null)
        {
            shrinkBar.duration = seconds;
            shrinkBar.StartShrink();
        }
    }

    public void Buy()
    {
        Debug.Log("Buy нажата");
        if (Bought) return;
        if (data == null) return;

        PlayerWallet wallet = PlayerWallet.Instance;
        if (wallet == null)
        {
            Debug.LogWarning("Cart: PlayerWallet не найден в сцене");
            return;
        }
        if (storage == null)
        {
            Debug.LogWarning("Cart: storage не назначен");
            return;
        }
        if (director == null) director = ClueDirector.Instance;
        if (director == null)
        {
            Debug.LogWarning("Cart: ClueDirector не найден");
            return;
        }
        if (!wallet.CanAfford(data.Prise))
        {
            Debug.Log("Не хватает денег: нужно " + data.Prise + ", есть " + wallet.balance);
            return;
        }

        wallet.Spend(data.Prise);
        wallet.AddNoise(data.Noise);
        Bought = true;
        transform.SetParent(storage, false);
        if (desc != null) desc.text = data.shopDescription;
        Direction = director.Roll(data.Clear);
        if (PlayerBeliefs.Instance != null) PlayerBeliefs.Instance.ApplyClue(Direction, data.Clear);
        if (hypothesis != null)
        {
            hypothesis.gameObject.SetActive(true);
            hypothesis.text = ClueDirector.Names[Direction];
        }
        if (shrinkBar != null) shrinkBar.StopAllCoroutines();
        if (timerVisual != null) timerVisual.SetActive(false);
        if (buyButton != null) buyButton.gameObject.SetActive(false);
        if (BlefButton != null) BlefButton.SetActive(true);
    }

    private void ApplySpriteSetToButton(Button button, ButtonStateSpriteSet spriteSet)
    {
        if (button == null || spriteSet == null) return;

        if (spriteSet.normalSprite != null)
        {
            if (button.targetGraphic is Image targetImg)
                targetImg.sprite = spriteSet.normalSprite;
            else if (button.image != null)
                button.image.sprite = spriteSet.normalSprite;
        }

        SpriteState state = button.spriteState;
        if (spriteSet.highlightedSprite != null) state.highlightedSprite = spriteSet.highlightedSprite;
        if (spriteSet.pressedSprite != null) state.pressedSprite = spriteSet.pressedSprite;
        if (spriteSet.selectedSprite != null) state.selectedSprite = spriteSet.selectedSprite;
        if (spriteSet.disabledSprite != null) state.disabledSprite = spriteSet.disabledSprite;
        button.spriteState = state;
    }

    private void ApplyButtonSprites(ButtonStateSpriteSet spriteSet)
    {
        if (spriteSet == null) return;

        ApplySpriteSetToButton(buyButton, spriteSet);

        if (BlefButton != null)
        {
            if (BlefButton.TryGetComponent(out Button blefBtn))
            {
                ApplySpriteSetToButton(blefBtn, spriteSet);
            }
            else if (BlefButton.TryGetComponent(out Image blefImg) && spriteSet.normalSprite != null)
            {
                blefImg.sprite = spriteSet.normalSprite;
            }
        }
    }

    public void SetVisualByType()
    {
        Color32 cardColor;
        ButtonStateSpriteSet buttonSprites;

        switch (type)
        {
            case "Эмоциональная":
                cardColor = new Color32(145, 0, 245, 255);
                buttonSprites = EmoSprites;
                typeCard.text = "Эмоциональный";
                bar.sprite = emoBar;
                break;
            case "Семантическая":
                cardColor = new Color32(245, 0, 204, 255);
                buttonSprites = SemSprites;
                typeCard.text = "Семантический";
                bar.sprite = semBar;
                break;
            case "Процедурная":
                cardColor = new Color32(0, 255, 221, 255);
                buttonSprites = ProcSprites;
                typeCard.text = "Процедурный";
                bar.sprite = procBar;
                break;
            case "Эпизодическая":
                cardColor = new Color32(255, 200, 0, 255);
                buttonSprites = EpiSprites;
                typeCard.text = "Эпизодический";
                bar.sprite = epiBar;
                break;
            default:
                return;
        }

        if (image != null)
            image.color = cardColor;
            oval.color = cardColor;
            typeCard.color = cardColor;

        ApplyButtonSprites(buttonSprites);
    }

    public void Setup(WitheesCards card)
    {
        if (card == null) return;
        data = card;
        type = card.Type != null ? card.Type.Trim() : "";
        if (title != null) title.text = card.WitheesName;
        if (noise != null) noise.text = "+" + card.Noise.ToString();
        if (desc != null) desc.text = card.description;
        if (clear != null) clear.text = "+" + (card.Clear * 100f).ToString("F0") + "%";
        if (price != null) price.text = "скупить " + card.Prise.ToString("N0");
        SetVisualByType();
    }

    void OnDestroy()
    {
        if (buyButton != null) buyButton.onClick.RemoveListener(Buy);
    }
}