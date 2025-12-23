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

    [SerializeField] protected CharInfoCtrl charInfoCtrl;
    protected override void Start()
    {
        base.Start();
        this.LoadCharacter();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharInfoCtrl();
    }
    protected virtual void LoadCharInfoCtrl()
    {
        if (this.charInfoCtrl != null) return;
        this.charInfoCtrl = GameObject.Find("CharacterInfoPanel").GetComponent<CharInfoCtrl>();
    }
    protected virtual void LoadCharacter()
    {
        Debug.Log("SelectedCharacter = " + PlayerPrefs.GetString("SelectedCharacter"));
        var characters = Resources.LoadAll<CharacterDataSO>("ShootableObject/CharacterData");

        foreach (var character in characters)
        {
            var btn = Instantiate(characterButtonPrefab, characterGrid);
            btn.name = character.characterName;
            btn.transform.Find("Model").GetComponent<Image>().sprite = character.icon;

            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                characterDataSO = character;
                this.charInfoCtrl.LoadStats(this.characterDataSO);
                Debug.Log("Selected: " + character.characterName);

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
