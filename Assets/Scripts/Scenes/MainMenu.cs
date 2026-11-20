using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private string nextScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void ShowOptions()
    {
        if (FrontierOverlay.Instance != null)
            FrontierOverlay.Instance.ShowDialog(FrontierRole.ColonyAdviser,"HOW TO PLAY",
                "Click: select unit | Right click: move\nWASD / arrows: pan | Scroll / Z / X: zoom\nTab: next unit | Enter: open town\nB: found colony | P: clear forest\nBackspace: end turn | Esc: close panel\nDrag goods between warehouse and ship cargo.\nRight click a colonist icon to mark for boarding.","CONTINUE");
    }
}
