using UnityEngine;
using UnityEngine.UI;
public class UIControlPanel : MonoBehaviour
{

    [SerializeField] private IKController iKController;
    [SerializeField] private PatientReset patientReset;
    [SerializeField] private Slider hipYawSlider, hipPitchSlider;
    private float startYaw, startPitch;

    void Awake()
    {
        if(patientReset == null)
            return;
        startYaw = hipYawSlider.value;
        startPitch = hipPitchSlider.value;
    }

    public void ResetPatient()
    {
        hipYawSlider.SetValueWithoutNotify(startYaw);
        hipPitchSlider.SetValueWithoutNotify(startPitch);
        iKController.ResetHips();
        patientReset.ResetPatient();
    }
    
    public void RotateHips(float amount) => iKController.RotateHips(amount);

    public void RotateHipsYaw(float amount) => iKController.RotateHipsYaw(amount);

    public void RotateHipsPitch(float amount) => iKController.RotateHipsPitch(amount);
    
}
