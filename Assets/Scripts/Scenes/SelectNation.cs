using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;
    [SerializeField] private TMP_Text selectedLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectEuropeNation(Mathf.Clamp(Settings.playerNationId, 0, 4));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectEuropeNation(int i)
    {
        index = Mathf.Clamp(i,0,4);
        Settings.playerNationId = index;

        if (leaderSprites != null && leaderSprites.Length > index && leaderSprites[index] != null)
            leaderImage.sprite = leaderSprites[index];
        if (selectedLabel != null) selectedLabel.text = ((Nation)index).ToString().ToUpperInvariant();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.RoyalCommission,
                ShowPrepareToLeave);
            return;
        }
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.Preparation, ShowLeftThePort);
            return;
        }
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.Departure, StartGame);
            return;
        }
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
