using UnityEngine;

public class SFXTest : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject enemy;
    [SerializeField] private GameObject poison;
    [SerializeField] private GameObject mine;
    private bool sprinting = false;

    public AK.Wwise.Event Player_Swim;
    public AK.Wwise.Event Player_Swim_SprintBurst;
    public AK.Wwise.Event Player_Defeated;
    public AK.Wwise.Event Player_Hurt;
    public AK.Wwise.Event Player_Hurt_Poison;
    //public AK.Wwise.Event Player_Stamina_Empty;
    public AK.Wwise.Event Enemy_Detected_Player;
    public AK.Wwise.Event AnglerFish_Attack;
    public AK.Wwise.Event Ambience_Poison;
    public AK.Wwise.Event Collect_FoodItem;
    public AK.Wwise.Event Collect_HealthItem;
    public AK.Wwise.Event Mine_Explode;
    public AK.Wwise.Event Button_Press;
    public AK.Wwise.Event StartButton_Press;
    //public AK.Wwise.Event Ambience_Ocean
    void Start()
    {
        sprinting = false;
        AkUnitySoundEngine.SetSwitch("Player_Swim_Switch", "Player_Swim_Normal", player);
        Player_Swim.Post(player);
        //Ambience_Poison.Post(poison);
    }

    public void Player_Swim_Switch_Trigger()
    {
        sprinting = !sprinting;
        switch (sprinting)
        {
            case true:
                AkUnitySoundEngine.SetSwitch("Player_Swim_Switch", "Player_Swim_Sprint", player);
            break;
            case false:
                AkUnitySoundEngine.SetSwitch("Player_Swim_Switch", "Player_Swim_Normal", player);
            break;
        }
    }
    public void Player_Swim_SprintBurst_Trigger()
    {
        Player_Swim_SprintBurst.Post(player);
    }
    public void Player_Defeated_Trigger()
    {
        Player_Swim.Stop(player);
        Player_Defeated.Post(player);
    }
    public void Player_Hurt_Trigger()
    {
        Player_Hurt.Post(player);
    }
    public void Player_Hurt_Poison_Trigger()
    {
        Player_Hurt_Poison.Post(player);
    }
    public void Player_Stamina_Empty_Trigger()
    {
        //Player_Stamina_Empty.Post(player);
    }
    public void Enemy_Detected_Player_Trigger()
    {
        Enemy_Detected_Player.Post(enemy);
    }
    public void AnglerFish_Attack_Trigger()
    {
        AnglerFish_Attack.Post(enemy);
    }
    public void Collect_FoodItem_Trigger()
    {
        Collect_FoodItem.Post(player);
    }
    public void Collect_HealthItem_Trigger()
    {
        Collect_HealthItem.Post(player);
    }
    public void Mine_Explode_Trigger()
    {
        Mine_Explode.Post(mine);
    }
    public void Button_Press_Trigger()
    {
        Button_Press.Post(gameObject);
    }
    public void StartButton_Press_Trigger()
    {
        StartButton_Press.Post(gameObject);
    }
    
}
