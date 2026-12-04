using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinPlane : MonoBehaviour
{
    public List<int> itemRequirements;
    [SerializeField] private int noOfLevels = 3;
    [SerializeField] private UIManager uIManager;

    private void NotEnoughItems()
    {
        uIManager.ShowNotEnoughItemsMsg();
    }

    public void StartNextLevel()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        if (currentLevel < noOfLevels) SceneManager.LoadScene(currentLevel + 1);
        else uIManager.ShowWin();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            bool enoughItems = true;
            for (int i = 0; i < itemRequirements.Count; i++)
            {
                Debug.Log(itemRequirements[i] + " required, player has " + player.itemsCollected[i]);
                if (player.itemsCollected[i] < itemRequirements[i])
                {
                    enoughItems = false;
                }
            }
            if (!enoughItems) NotEnoughItems();
            else 
            {
                StartNextLevel();
                if (SceneManager.GetActiveScene().buildIndex >= noOfLevels) player.GameWin();
            }
        }
    }
}
