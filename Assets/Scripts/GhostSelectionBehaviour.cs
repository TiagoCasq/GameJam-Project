using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using TMPro;
using System.Linq;

public class GhostSelectionBehaviour : MonoBehaviour
{

    [SerializeField] private TMP_Dropdown GhostSelectionUI;
    [SerializeField] private Toggle[] Evidences;
    [SerializeField] private Canvas EndingScreen;
    [SerializeField] private TMP_Text GameResult;
    [SerializeField] private TMP_Text CorrectGhost;

    private List<string> AllGhosts;
    private List<string> PossibleGhosts;

    private List<string> ChosenEvidence;

    private GhostHandler GHInstance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChosenEvidence = new List<string>();
        GHInstance = GhostHandler.Instance;
        AllGhosts = GHInstance.GetAllGhosts();
        PossibleGhosts = GHInstance.GetAllGhosts();

        GhostSelectionUI.ClearOptions();

        GhostSelectionUI.AddOptions(PossibleGhosts);

        foreach (Toggle EvidenceToggle in Evidences)
        {
            Debug.Log(EvidenceToggle.name);
            EvidenceToggle.onValueChanged.AddListener(state => GetEvidenceCheck(state, EvidenceToggle.name));
        }

    }

    private void UpdateOptions()
    {
        GhostSelectionUI.ClearOptions();
        GhostSelectionUI.AddOptions(PossibleGhosts);
    }

    public void ConfirmGhost()
    {
        string ghost = GHInstance.GetGhost();
        string selectedGhost = GhostSelectionUI.options[GhostSelectionUI.value].text;

        if(selectedGhost == ghost)
        {
            Time.timeScale = 0f;
            EndingScreen.enabled = true;
            GameResult.text = "You guessed it right!";
            Debug.Log("nice");

        } else
        {
            Debug.Log("Dumbass");
            Time.timeScale = 0f;
            GameResult.text = "You guessed the wrong ghost";
            CorrectGhost.text = "The correct ghost was: " + ghost;
            CorrectGhost.enabled = true;
            EndingScreen.enabled = true;
        }

    }

    public void GetEvidenceCheck(bool EvidenceBool, string Evidence)
    {
        if (EvidenceBool == true)
        {
            ChosenEvidence.Add(Evidence);
        } else
        {
            ChosenEvidence.Remove(Evidence);
        }
        CheckIfEvidence();
    }

    private void CheckIfEvidence()
    {
        
        PossibleGhosts.Clear();
        if(ChosenEvidence.Count() > 0)
        {
            Debug.Log("Has Evidences");
            foreach (string ghost in AllGhosts)
            {
                Debug.Log("Checking for " + ghost);

                string[] GhostAtributes = GHInstance.GetSpecificAtrributes(ghost);
                bool AddAble = false;

                foreach(string GEv in GhostAtributes)
                {
                    Debug.Log(GEv);
                }

                foreach (string Evidence in ChosenEvidence)
                {
                    Debug.Log("Evidence: " + Evidence);
                        if (GhostAtributes.Contains(Evidence))
                        {
                            AddAble = true;
                        } else
                        {
                            AddAble = false;
                            break;
                        }

                }

                if (AddAble)
                {
                    PossibleGhosts.Add(ghost);
                }
            }

        } else
        {
            Debug.Log("Does not have evidences");
            PossibleGhosts = GHInstance.GetAllGhosts();
        }
        
        UpdateOptions();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
