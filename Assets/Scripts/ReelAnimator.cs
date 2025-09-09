using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelAnimator : MonoBehaviour
{
    public RectTransform reelContent;
    public Reel reel;
    public SlotMachineManager slotManager;
    public int reelIndex;

    /// <summary>
    /// Sets the reel to display the final symbols immediately
    /// </summary>
    public void StartSpin(List<Symbol> finalSymbols)
    {
        SetFinalSymbols(finalSymbols);
    }

    /// <summary>
    /// Directly sets the symbols in the reel to the final results
    /// </summary>
    private void SetFinalSymbols(List<Symbol> finalSymbols)
    {
        for (int i = 0; i < reelContent.childCount && i < finalSymbols.Count; i++)
        {
            var symbolImage = reelContent.GetChild(i).GetComponent<Image>();
            if (symbolImage != null)
            {
                symbolImage.sprite = finalSymbols[i].sprite;
                symbolImage.name = finalSymbols[i].name;
            }
        }
    }

}

