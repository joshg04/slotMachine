using UnityEngine;

public class LeverClickHandler : MonoBehaviour
{
   public SlotMachineManager slotMachineManager;

   private void OnMouseDown(){
        if (slotMachineManager != null){
            slotMachineManager.Spin();
        }
        else{
            Debug.LogWarning("not assigned");
        }
   }
}
