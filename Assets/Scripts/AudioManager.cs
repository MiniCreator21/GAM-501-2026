using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private bool debugLogAudio = false;

    [SerializeField] private GameObject player;
    [SerializeField] private GameObject poison;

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
    public AK.Wwise.Event Button_Press;
    public AK.Wwise.Event StartButton_Press;
    public AK.Wwise.Event Ambience_Ocean;
    void Start()
    {
        Player_Swim_Switch_Trigger(false);
        Player_Swim.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Swim LOOP started");
        Ambience_Poison.Post(poison);
        if (debugLogAudio) Debug.Log("AUDIO: Ambience_Poison LOOP started");
        Ambience_Ocean.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Ambience_Ocean LOOP started");
    }

    public void Player_Swim_Switch_Trigger(bool sprinting)
    {
        switch (sprinting)
        {
            case true:
                AkUnitySoundEngine.SetSwitch("Player_Swim_Switch", "Player_Swim_Sprint", player);
                if (debugLogAudio) Debug.Log("AUDIO: Player_Swim_Switch -> Player_Swim_Sprint");
            break;
            case false:
                AkUnitySoundEngine.SetSwitch("Player_Swim_Switch", "Player_Swim_Normal", player);
                if (debugLogAudio) Debug.Log("AUDIO: Player_Swim_Switch -> Player_Swim_Normal");
            break;
        }
    }
    public void Player_Swim_SprintBurst_Trigger()
    {
        Player_Swim_SprintBurst.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Swim_SprintBurst");
    }
    public void Player_Defeated_Trigger()
    {
        Player_Swim.Stop(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Swim LOOP stopped");
        Player_Defeated.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Defeated");
    }
    public void Player_Hurt_Trigger()
    {
        Player_Hurt.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Hurt");
    }
    public void Player_Hurt_Poison_Trigger()
    {
        Player_Hurt_Poison.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Hurt_Poison");
    }
    public void Player_Stamina_Empty_Trigger()
    {
        //Player_Stamina_Empty.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Player_Stamina_Empty");
    }
    public void Enemy_Detected_Player_Trigger(GameObject enemy)
    {
        Enemy_Detected_Player.Post(enemy);
        if (debugLogAudio) Debug.Log("AUDIO: Enemy_Detected_Player");
    }
    public void AnglerFish_Attack_Trigger(GameObject anglerFish)
    {
        AnglerFish_Attack.Post(anglerFish);
        if (debugLogAudio) Debug.Log("AUDIO: AnglerFish_Attack");
    }
    public void Collect_FoodItem_Trigger()
    {
        Collect_FoodItem.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Collect_FoodItem");
    }
    public void Collect_HealthItem_Trigger()
    {
        Collect_HealthItem.Post(player);
        if (debugLogAudio) Debug.Log("AUDIO: Collect_HealthItem");
    }
    public void Button_Press_Trigger()
    {
        Button_Press.Post(gameObject);
        if (debugLogAudio) Debug.Log("AUDIO: Button_Press");
    }
    public void StartButton_Press_Trigger()
    {
        StartButton_Press.Post(gameObject);
        if (debugLogAudio) Debug.Log("AUDIO: StartButton_Press");
    }
    
}
