using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class MemoryGameManagerUI : MonoBehaviour
{
    [Header("Configuración del grid")]
    public GameObject cardPrefab;       
    public Transform gridParent;       
    public int rows = 3;
    public int cols = 4;

    [Header("Sprites")]
    public List<Sprite> frontSprites;  
    public Sprite backSprite;           

    [Header("Escena siguiente")] 
    public string nextSceneName;        
    public float delayBeforeLoad = 1f;  

    private List<CardUI> allCards = new List<CardUI>();
    private CardUI firstSelected = null;
    private CardUI secondSelected = null;
    private bool waiting = false;        
    private bool canFlip = true;        
    private int matchedPairs = 0;       
    private int totalPairs;               

    void Start()
    {
        InitializeGame();
    }

    public void InitializeGame()
    {

        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }
        allCards.Clear();


        matchedPairs = 0;
        totalPairs = frontSprites.Count; 


        List<int> cardIds = new List<int>();
        for (int i = 0; i < frontSprites.Count; i++)
        {
            cardIds.Add(i);
            cardIds.Add(i);
        }


        System.Random rng = new System.Random();
        cardIds = cardIds.OrderBy(x => rng.Next()).ToList();


        for (int i = 0; i < cardIds.Count; i++)
        {
            GameObject newCardObj = Instantiate(cardPrefab, gridParent);


            newCardObj.SetActive(true);

            CardUI card = newCardObj.GetComponent<CardUI>();

            if (card != null)
            {
                card.enabled = true;
                Button btn = card.GetComponent<Button>();
                if (btn != null) btn.enabled = true;
                Image img = card.GetComponent<Image>();
                if (img != null) img.enabled = true;
            }

            int id = cardIds[i];
            card.cardId = id;
            card.frontSprite = frontSprites[id];
            card.backSprite = backSprite;


            card.ForceSetBack();

            allCards.Add(card);
        }

        GridLayoutGroup grid = gridParent.GetComponent<GridLayoutGroup>();
        if (grid != null && grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
        {
            grid.constraintCount = cols;
        }
    }


    public bool CanFlip()
    {
        return !waiting && canFlip;
    }


    public void CardRevealed(CardUI card)
    {
        if (firstSelected == null)
        {
            firstSelected = card;
        }
        else if (secondSelected == null && firstSelected != card)
        {
            secondSelected = card;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        waiting = true;
        canFlip = false;


        yield return new WaitForSeconds(0.5f);

        if (firstSelected.cardId == secondSelected.cardId)
        {

            firstSelected.SetMatched();
            secondSelected.SetMatched();

           
            matchedPairs++;
            CheckGameComplete();
        }
        else
        {

            firstSelected.SetBack();
            secondSelected.SetBack();
        }


        firstSelected = null;
        secondSelected = null;
        waiting = false;
        canFlip = true;
    }


    private void CheckGameComplete()
    {
        if (matchedPairs >= totalPairs)
        {
            Debug.Log("¡Juego completado! Cargando siguiente escena...");
            StartCoroutine(LoadNextSceneAfterDelay());
        }
    }


    private IEnumerator LoadNextSceneAfterDelay()
    {

        yield return new WaitForSeconds(delayBeforeLoad);


        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("No se ha especificado un nombre de escena para cargar");
        }
    }


    public void RestartGame()
    {
        StopAllCoroutines();
        waiting = false;
        canFlip = true;
        firstSelected = null;
        secondSelected = null;
        matchedPairs = 0; 


        foreach (CardUI card in allCards)
        {
            card.ResetCard();
        }
    }
}