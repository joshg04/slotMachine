using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class SlotMachineManager : MonoBehaviour
{
    public List<Reel> reels;
    public List<SpriteRenderer> multiplierSprites;
    public List<ReelSlotGroup> reelSlots = new List<ReelSlotGroup>();
    private List<List<Symbol>> currentReelSymbols = new List<List<Symbol>>(); //list of each reel's symbols
    public int betMultiplier = 1;
    public int spinBaseCost = 5;
    public int playerCredits = 100;
    public TMP_Text spinCostText;
    public TMP_Text credits;

    public List<ReelAnimator> reelAnimators; // assign in inspector

    //Bonus UI 
    public GameObject bonusUI;
    public Button spinButton;
    public TMP_Text bonusResultText;
    public Image wheelImage;
    public List<BonusReward> bonusRewards = new List<BonusReward>();
    public float spinDuration = 2f;
    private BonusReward selectedBonus;

    void Start()
    {
        SetMultiplier(betMultiplier); // Ensure UI reflects initial multiplier
    }

    public void OnSpinBonusWheel()
    {
        spinButton.interactable = false;
        StartCoroutine(SpinBonusRoutine());
    }

    private IEnumerator SpinBonusRoutine()
    {
        // Apply reward
        
        playerCredits += selectedBonus.value;
        Debug.Log($"🎉 You won {selectedBonus.value} credits!");
        yield return new WaitForSeconds(2f);
        bonusUI.SetActive(false);
        credits.text = $"Credits: {playerCredits}";

    }

    //Handles choosing bonus reward with weight dist. system
    private BonusReward GetRandomBonusReward(){
        int totalWeight = 0;

        foreach(var reward in bonusRewards){
            totalWeight += reward.weight;
        }

        int roll = Random.Range(0, totalWeight);
        int current = 0;

        foreach(var reward in bonusRewards){
            current += reward.weight;
            if(current > roll){
                return reward;
            }
        }

        return bonusRewards[0];
    }

    //sets inactive bonus wheel as active
    public void ShowBonusWheel(){
        selectedBonus = GetRandomBonusReward();
        bonusUI.SetActive(true);
        spinButton.interactable = true;
    }


    //checks if bonus
    private void CheckForBonusTrigger(){
        int bonusCount = 0;

        foreach(var reel in currentReelSymbols){
            foreach(var symbol in reel){
                if(symbol.isBonus){
                    bonusCount++;
                }
            }
        }

        if(bonusCount >= 3){
            ShowBonusWheel();
        }
    }

    //Starts spin state
    //Deducts from player credits, gets symbol for reel, and loads into array
    public void Spin()
{
    currentReelSymbols.Clear();

    int spinCost = spinBaseCost * betMultiplier;

    if (playerCredits < spinCost)
    {
        Debug.Log("Insufficient Credits");
        return;
    }

    playerCredits -= spinCost;

    // Generate final results for all reels and set them immediately
    for (int i = 0; i < reels.Count; i++)
    {
        List<Symbol> result = reels[i].GetRandomSymbols(3);
        currentReelSymbols.Add(result);
        reelAnimators[i].StartSpin(result); // immediately set final symbols
    }

    // Check wins immediately since there's no animation delay
    CheckWinsAndTriggers();
}

/// <summary>
/// Checks for wins and triggers immediately (no animation delays)
/// </summary>
private void CheckWinsAndTriggers()
{
    int payout = CheckLineWins();
    playerCredits += payout;
    credits.text = $"Credits: {playerCredits}";
    Debug.Log($"Total payout: {payout}. New credit balance: {playerCredits}");

    CheckForBonusTrigger();
}


    private IEnumerator WaitAndCheckWins(){
        yield return new WaitForSeconds(0f);
        int payout = CheckLineWins();
        playerCredits += payout;
        credits.text = $"Credits: {playerCredits}";
        Debug.Log($"Total payout: {payout}. New credit balance: {playerCredits}");
        CheckForBonusTrigger();
    }

    int[][] lineIndices = new int[][]{
        new int[] { 0, 0, 0 }, // Top
        new int[] { 1, 1, 1 }, // Middle
        new int[] { 2, 2, 2 }, // Bottom
        new int[] { 0, 1, 2 }, // TL to BR
        new int[] { 2, 1, 0 }, // BL to TR

        new int[] { 0, 0, 1 }, // TL - TM - MR
        new int[] { 0, 1, 1 }, // TL - MM - MR
        new int[] { 0, 1, 0 }, // TL - MM - TR

        new int[] { 1, 0, 1 }, // TL - TM - MR
        new int[] { 1, 0, 0 }, // TL - MM - MR
        new int[] { 1, 1, 0 }, // TL - MM - TR       
        new int[] { 1, 1, 2 }, // TL - TM - MR
        new int[] { 1, 2, 1 }, // TL - MM - MR
        new int[] { 1, 2, 2 }, // TL - MM - TR

        new int[] { 2, 1, 1 }, // TL - TM - MR
        new int[] { 2, 1, 2 }, // TL - MM - MR
        new int[] { 2, 2, 1 }, // TL - MM - TR
    };


    //Checks for line wins
    private int CheckLineWins(){

        int totalPayout = 0;

        foreach (var line in lineIndices){
            Symbol s1 = currentReelSymbols[0][line[0]];
            Symbol s2 = currentReelSymbols[1][line[1]];
            Symbol s3 = currentReelSymbols[2][line[2]];

            string target = s1.isWild ? s2.name : s1.name;

            if ((s2.name == target || s2.isWild) &&
                (s3.name == target || s3.isWild)){
                Debug.Log($"✅ Line Win! Pattern {line[0]}-{line[1]}-{line[2]} with symbol {target}");

                Symbol baseSymbol = s1.isWild ? s2 : s1;
                int linePayout = baseSymbol.basePayout * betMultiplier;

                Debug.Log($"✅ Win on {target}! Pays {linePayout} credits");

                totalPayout += linePayout;

            }
        }

        return totalPayout;
    }


    //Multiplier Buttons
    public void SetMultiplier(int multiplier){
        betMultiplier = multiplier;

        int spinCost = spinBaseCost * betMultiplier;

        if(spinCostText != null){
            spinCostText.text = $"Bet: {spinCost}";
        }

        Debug.Log($"Bet Multiplier: {betMultiplier}");

        for (int i = 0; i < multiplierSprites.Count; i++)
        {
            bool selected = (i + 1 == multiplier);
            multiplierSprites[i].color = selected ? Color.yellow : Color.white;
        }
    }
}
