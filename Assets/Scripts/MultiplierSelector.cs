using UnityEngine;

public class MultiplierSelector : MonoBehaviour
{
    public int multiplierValue = 1;
    public SlotMachineManager slotManager;

    void OnMouseDown()
    {
        slotManager.SetMultiplier(multiplierValue);
        
        Debug.Log($"multiplier: {multiplierValue}");
    }
}
