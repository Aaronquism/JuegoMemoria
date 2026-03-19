using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardUI : MonoBehaviour
{
    [Header("Referencias")]
    public Image cardImage;          
    public Button button;            

    [Header("Datos de la carta")]
    public int cardId;              
    public Sprite frontSprite;       
    public Sprite backSprite;        

    [Header("Estado")]
    public bool isMatched = false;  
    public bool isFlipped = false;  

    private MemoryGameManagerUI gameManager;

    void Awake()
    {
      
        if (cardImage == null) cardImage = GetComponent<Image>();
        if (button == null) button = GetComponent<Button>();


        button.onClick.RemoveAllListeners();


        button.onClick.AddListener(OnCardClicked);


        if (button != null)
        {
            button.interactable = true;
        }
    }

    void Start()
    {
        gameManager = FindObjectOfType<MemoryGameManagerUI>();
        SetBack(); 
    }

    void OnCardClicked()
    {
        if (!isMatched && !isFlipped && gameManager.CanFlip())
        {
            
            cardImage.sprite = frontSprite;
            isFlipped = true;
            gameManager.CardRevealed(this);
        }
    }

    public void SetBack()
    {
        cardImage.sprite = backSprite;
        isFlipped = false;
    }

    public void SetMatched()
    {
        isMatched = true;
        button.interactable = false; 
    }

    public void ResetCard()
    {
        isMatched = false;
        isFlipped = false;
        SetBack();
        button.interactable = true;
    }


    public void ForceSetBack()
    {
        cardImage.sprite = backSprite;
        isFlipped = false;
    }
}