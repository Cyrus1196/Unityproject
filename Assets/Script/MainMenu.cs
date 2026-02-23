using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Weapon Selection UI")]
    public GameObject weaponSelectPanel;

    private bool weaponChosen = false;

    // ======================
    // EXISTING PLAY BUTTON
    // ======================
    public void PlayGame()
    {
        // Instead of loading scene directly,
        // show weapon selection first
        weaponSelectPanel.SetActive(true);
    }

    // ======================
    // WEAPON CHOICES
    // ======================
    public void ChooseBat()
    {
        GameManager.Instance.selectedWeapon = GameManager.WeaponChoice.Bat;
        weaponChosen = true;
        Debug.Log("Bat selected");
    }

    public void ChooseCrowbar()
    {
        GameManager.Instance.selectedWeapon = GameManager.WeaponChoice.Crowbar;
        weaponChosen = true;
        Debug.Log("Crowbar selected");
    }

    // ======================
    // CONFIRM & START GAME
    // ======================
    public void ConfirmWeaponAndStart()
    {
        if (!weaponChosen)
        {
            Debug.Log("Please select a weapon first!");
            return;
        }

        SceneManager.LoadScene("Game");
    }

    // ======================
    // EXISTING QUIT BUTTON
    // ======================
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }


    public void SelectBat()
{
    WeaponSelection.useBat = true;
}

public void SelectCrowbar()
{
    WeaponSelection.useBat = false;
}
}