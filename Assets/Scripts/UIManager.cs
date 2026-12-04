using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private float livesIndicatorUpdateTime = 1.5f;
    private float livesIndicatorUpdateSpeed;
    [SerializeField] private Slider livesIndicator;
    private float targetLivesIndicatorValue;
    [SerializeField] private Slider staminaBar;
    [SerializeField] private GameObject collectedItemsIndicator;
    private List<TMP_Text> itemNumberTexts;
    [SerializeField] private GameObject collectedItemIcon;
    [SerializeField] private float messageShowTime = 8f;
    [SerializeField] private GameObject notEnoughItemsMsg;
    [SerializeField] private GameObject youWinMsg;
    [SerializeField] private GameObject youLoseMsg;
    [SerializeField] private WinPlane winPlane;
    private Player player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        UpdateLivesIndicatorUpdateSpeed();
        InitialiseCollectedItemsIndicator();
        InitialiseMessages();
    }
    private void InitialiseMessages()
    {
        notEnoughItemsMsg.SetActive(false);
        youWinMsg.SetActive(false);
        youLoseMsg.SetActive(false);
    }
    private void InitialiseCollectedItemsIndicator()
    {
        itemNumberTexts = new();
        for (int i = 0; i < player.collectableItems.Length; i++)
        {
            GameObject newCollectedItemIcon = Instantiate(collectedItemIcon, collectedItemsIndicator.transform);
            newCollectedItemIcon.GetComponentInChildren<Image>().sprite = player.collectableItems[i].sprite;
            itemNumberTexts.Add(newCollectedItemIcon.GetComponentInChildren<TMP_Text>());
        }
        for (int i = 0; i < itemNumberTexts.Count; i++)
        {
            itemNumberTexts[i].text = "x0";
        }
    }
    private void UpdateLivesIndicatorUpdateSpeed()
    {
        livesIndicatorUpdateSpeed = player.maxLives / 100 / livesIndicatorUpdateTime;
    }

    void Update()
    {
        UpdateLivesIndicator();
        UpdateStaminaBar();
        UpdateCollectedItemsIndicator();
    }
    private void UpdateLivesIndicator()
    {
        targetLivesIndicatorValue = Mathf.InverseLerp(0, player.maxLives, player.lives);
        if (livesIndicator.value != targetLivesIndicatorValue) livesIndicator.value += Mathf.Abs(targetLivesIndicatorValue - livesIndicator.value) < livesIndicatorUpdateSpeed * Time.deltaTime ? targetLivesIndicatorValue - livesIndicator.value : Mathf.Sign(targetLivesIndicatorValue - livesIndicator.value) * livesIndicatorUpdateSpeed * Time.deltaTime;
    }
    private void UpdateStaminaBar()
    {
        staminaBar.value = Mathf.InverseLerp(0, player.maxStamina, player.stamina);
    }
    private void UpdateCollectedItemsIndicator()
    {
        for (int i = 0; i < player.itemsCollected.Length; i++)
        {
            itemNumberTexts[i].text = player.itemsCollected[i] + "/" + winPlane.itemRequirements[i];
        }
    }

    private IEnumerator WaitMessageTimer(GameObject message)
    {
        yield return new WaitForSeconds(messageShowTime);
        message.SetActive(false);
    }
    public void ShowNotEnoughItemsMsg()
    {
        notEnoughItemsMsg.SetActive(true);
        StartCoroutine(WaitMessageTimer(notEnoughItemsMsg));
    }
    public void ShowLose()
    {
        youLoseMsg.SetActive(true);
    }
    public void ShowWin()
    {
        youWinMsg.SetActive(true);
    }
    public void ToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
