using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WSG;

public class SM_MainButtons : MonoBehaviour
{
    private GameObject canv, B_StartGame, B_Mods, B_Settings, B_About, B_Exit;

    void StartGame()
    {
        SceneManager.LoadScene(sceneName:"Game");
    }

    void Mods()
    {
        print("mods");
    }

    void Settings()
    {
        print("settings");
    }

    void About()
    {
        print("about");
    }

    void Exit()
    {
        Application.Quit();
    }

    private void Awake()
    {
        canv = WSG.Get.Camera.G("Canvas");
        B_StartGame = canv.G("Button_StartGame");
        B_Mods = canv.G("Button_Mods");
        B_Settings = canv.G("Button_Settings");
        B_About = canv.G("Button_About");
        B_Exit = canv.G("Button_Exit");

        B_StartGame.C<Button>().onClick.AddListener(StartGame);
        B_Mods.C<Button>().onClick.AddListener(Mods);
        B_Settings.C<Button>().onClick.AddListener(Settings);
        B_About.C<Button>().onClick.AddListener(About);
        B_Exit.C<Button>().onClick.AddListener(Exit);
    }
}
