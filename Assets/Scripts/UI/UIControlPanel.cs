using UnityEngine;
public class UIControlPanel : MonoBehaviour
{

    [SerializeField] private IKController iKController;
    
    public void RotateHips(float amount) => iKController.RotateHips(amount);

    public void RotateHipsYaw(float amount) => iKController.RotateHipsYaw(amount);

    public void RotateHipsPitch(float amount) => iKController.RotateHipsPitch(amount);
    
}
