using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterSelectUI : MonoBehaviourCtrl
{
    private CharacterDataSO characterDataSO;

    public Transform characterGrid;
    public GameObject characterButtonPrefab;

    private ShootableObjectSO selectedCharacter;

    protected override void Start()
    {
        base.Start();
        this.LoadCharacter();
    }

    protected virtual void LoadCharacter()
    {
        Debug.Log("SelectedCharacter = " + PlayerPrefs.GetString("SelectedCharacter"));
        var characters = Resources.LoadAll<CharacterDataSO>("ShootableObject/CharacterData");

        foreach (var character in characters)
        {
            var btn = Instantiate(characterButtonPrefab, characterGrid);
            btn.name = this.characterButtonPrefab.name;
            btn.transform.Find("Model").GetComponent<Image>().sprite = character.icon;

            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                characterDataSO = character;
                Debug.Log("Selected: " + character.name);
            });
        }
    }

    public void OnClickConfirm()
    {
        if (characterDataSO != null)
        {
            // Save selected character name to PlayerPrefs
            PlayerPrefs.SetString("SelectedCharacter", characterDataSO.name);

            // Go to main game screen
            SceneManager.LoadScene("GameScreen");
        }
    }
}
