using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InteractUI : MonoBehaviour
{
    public TMP_Text interactText;
    public float interactRadius = 5f;

    private Animal trappedAnimal;
    private Hunter nearestHunter;

    void Update()
    {
        CheckTrappedAnimal();
        CheckNearestHunter();
        UpdateUI();
        HandleInteraction();
    }

    void CheckTrappedAnimal()
    {
        // Cari animal yang sedang ter-trap di sekitar
        Animal[] animals = FindObjectsOfType<Animal>();
        trappedAnimal = null;

        foreach (var a in animals)
        {
            if (a.currentState == Animal.AnimalState.Trapped)

            {
                float dist = Vector3.Distance(transform.position, a.transform.position);

                if (dist <= interactRadius)
                {
                    trappedAnimal = a;
                    return;
                }
            }
        }
    }

    void CheckNearestHunter()
    {
        Hunter[] hunters = FindObjectsOfType<Hunter>();
        nearestHunter = null;

        foreach (var h in hunters)
        {
            if (!h.IsCaught)
            {
                float dist = Vector3.Distance(transform.position, h.transform.position);

                if (dist <= interactRadius)
                {
                    nearestHunter = h;
                    return;
                }
            }
        }
    }

    void UpdateUI()
    {
        if (trappedAnimal != null)
        {
            interactText.text = "Tekan [E] untuk melepas hewan dari trap";
            interactText.alpha = 1f;
        }
        else if (nearestHunter != null)
        {
            interactText.text = "Tekan [E] untuk menangkap hunter";
            interactText.alpha = 1f;
        }
        else
        {
            interactText.text = "";
            interactText.alpha = 0f;
        }
    }

    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (trappedAnimal != null)
            {
                trappedAnimal.ReleaseFromTrap();
                return;
            }

            if (nearestHunter != null)
            {
                nearestHunter.Caught();
                Debug.Log("Hunter tertangkap oleh player!");
                return;
            }
        }
    }
}
