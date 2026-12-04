using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class MenuPause : MonoBehaviour
{
    // Member Variables
    [SerializeField] private MenuController controller;
    [SerializeField] private Button         buttonResume;
    [SerializeField] private Button         buttonSave;
    [SerializeField] private Button         buttonRestart;
    [SerializeField] private Button         buttonQuit;
    [SerializeField] private TMP_Text       textSaved;

    private void Awake()
    {
        MenuStyle.Apply(buttonResume );
        MenuStyle.Apply(buttonSave   );
        MenuStyle.Apply(buttonRestart);
        MenuStyle.Apply(buttonQuit   );
    }

    private void OnEnable()
    {
        Update();   // Flashes if Not Called
    }

    private void Update()
    {
        textSaved.text = GameData.INSTANCE.IsRecentlySaved() ? "Game Saved!" : "";
    }

    public void PressedSave()
    {
        EventSystem.current.SetSelectedGameObject(null);

        controller.Save();
    }
}
