using UnityEngine;
using UnityEngine.Events;

public class SFXTest : MonoBehaviour
{
    [SerializeField] private GameObject Player_Swim;
    [SerializeField] private GameObject Poison;
    private bool sprinting = false;

    public UnityEvent<bool> Player_Swim_Switch;
    public UnityEvent Player_Swim_SprintBurst;
    public UnityEvent Player_Defeated;
    public UnityEvent Player_Hurt;
    public UnityEvent Player_Hurt_Poison;
    public UnityEvent Player_Stamina_Empty;
    public UnityEvent Enemy_Detected_Player;
    public UnityEvent AnglerFish_Attack;
    public UnityEvent Collect_FoodItem;
    public UnityEvent Collect_HealthItem;
    public UnityEvent Mine_Explode;
    public UnityEvent Button_Press;
    public UnityEvent StartButton_Press;

    void Start()
    {
        sprinting = false;
        Player_Swim_Switch.Invoke(sprinting);
    }

    public void Player_Swim_Switch_Trigger()
    {
        sprinting = !sprinting;
        Player_Swim_Switch.Invoke(sprinting);
    }
    public void Player_Swim_SprintBurst_Trigger()
    {
        Player_Swim_SprintBurst.Invoke();
    }
    public void Player_Defeated_Trigger()
    {
        Player_Defeated.Invoke();
    }
    public void Player_Hurt_Trigger()
    {
        Player_Hurt.Invoke();
    }
    public void Player_Hurt_Poison_Trigger()
    {
        Player_Hurt_Poison.Invoke();
    }
    public void Player_Stamina_Empty_Trigger()
    {
        Player_Stamina_Empty.Invoke();
    }
    public void Enemy_Detected_Player_Trigger()
    {
        Enemy_Detected_Player.Invoke();
    }
    public void AnglerFish_Attack_Trigger()
    {
        AnglerFish_Attack.Invoke();
    }
    public void Collect_FoodItem_Trigger()
    {
        Collect_FoodItem.Invoke();
    }
    public void Collect_HealthItem_Trigger()
    {
        Collect_HealthItem.Invoke();
    }
    public void Mine_Explode_Trigger()
    {
        Mine_Explode.Invoke();
    }
    public void Button_Press_Trigger()
    {
        Button_Press.Invoke();
    }
    public void StartButton_Press_Trigger()
    {
        StartButton_Press.Invoke();
    }
}
