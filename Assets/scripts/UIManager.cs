using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject mainPanel;

    [SerializeField]
    private GameObject[] heroStatsPanel;

    [SerializeField]
    private Image[] charImage;

    [SerializeField]
    private TMP_Text[] nameText;

    [SerializeField]
    private TMP_Text[] hpText;

    [SerializeField]
    private TMP_Text[] mpText;

    [SerializeField]
    private TMP_Text[] lvlText;

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }

    private void UpdateHeroStatsPanel()
    {
        Hero[] heroes = MapManager.instance.Heros;

        for (int i = 0; i < heroes.Length; i++ )
        {
            if ( heroes[i].gameObject.activeInHierarchy)
            {
                heroStatsPanel[i].SetActive(true);

                charImage[i].sprite = heroes[i].CharImage;
                nameText[i].text = heroes[i].HeroName;
                hpText[i].text = string.Format("HP: {0}/{1}", heroes[i].CurHP, heroes[i].MaxHP);
                mpText[i].text = string.Format("MP: {0}/{1}", heroes[i].CurMP, heroes[i].MaxHP);
                lvlText[i].text = string.Format("Lvl: {0}", heroes[i].Level);
            }
            else
            {
                heroStatsPanel[i].SetActive(false);
            }
        }
    }

    public void ToggleMainPanel(bool flag)
    {
        if (flag)
        {
            UpdateHeroStatsPanel();
            MapManager.instance.Player.CanMove = false;
        }
        else
        {
            MapManager.instance.Player.CanMove = true;
        }

        mainPanel.SetActive(flag);
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (mainPanel.activeInHierarchy)
                ToggleMainPanel(false);
            
            else
                ToggleMainPanel(true);
        }
    }
}
